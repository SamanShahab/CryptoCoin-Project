using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private Mydbcontext db;
        private EmailService email;
        private SmsService sms;
        public HomeController(Mydbcontext mydb, EmailService e, SmsService mysms)
        {
            db = mydb;
            email = e;
            sms = mysms;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Services()
        {
            return View();
        }
        public IActionResult Login()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Login(UsersModel user)
        {
            {
                var data = db.Users.FirstOrDefault(a => a.Email == user.Email);

                if (data != null)
                {
                    var passhasher = new PasswordHasher<UsersModel>();
                    var result = passhasher.VerifyHashedPassword(user, data.Password, user.Password);

                    if (result == PasswordVerificationResult.Success)
                    {
                        HttpContext.Session.SetInt32("userid", data.Id);
						HttpContext.Session.SetString("status", data.Status);
						HttpContext.Session.SetString("username", data.Name);
						HttpContext.Session.SetString("useremail", data.Email);
						return RedirectToAction("Index","Main");
                    }
                    else
                    {
                        ModelState.AddModelError("Password", "Invalid Password");
                        return View(user);
                    }



                }
                else
                {
                    ModelState.AddModelError("Email", "Invalid Email Address");
                    return View(user);
                }
            }

        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Register()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Register(UsersModel user)
        {
            if (ModelState.IsValid)
            {
                var data = db.Users.FirstOrDefault(a => a.Email == user.Email);
                if (data == null)
                {
                    var passhasher = new PasswordHasher<UsersModel>();
                    var hashpass = passhasher.HashPassword(user, user.Password);
                    user.AccountNumber = GenerateUniqueAccountNumber();
                    try { email.SendEmail(user.Email, "My Bank Account Num", user.AccountNumber); } catch { }
                    try { 
                        var phone = "+92" + user.Contact;
                        sms.SendSms(phone, $"My Bank Account Num {user.AccountNumber}");
                        user.Contact = phone;
                    } catch { }
                    user.Password = hashpass;
                    user.Status = "User";
                    user.Balance = 0;
                    db.Users.Add(user);
                    db.SaveChanges();
                    // auto-login after register
                    var saved = db.Users.FirstOrDefault(a => a.Email == user.Email);
                    HttpContext.Session.SetInt32("userid", saved.Id);
                    HttpContext.Session.SetString("status", saved.Status);
                    HttpContext.Session.SetString("username", saved.Name);
                    HttpContext.Session.SetString("useremail", saved.Email);
                    return RedirectToAction("Index", "Main");
                }
                else
                {
                    ModelState.AddModelError("Email", "Email already taken");
                    return View(user);
                }
            }
            else
            {
                return View(user);
            }

        }
        private string GenerateUniqueAccountNumber()
        {
            string accountNumber = "";
            bool isUnique = false;
            Random random = new Random(); // Instantiate Random outside the loop

            // Loop until we generate a unique account number
            while (!isUnique)
            {
                // Generate a random 12-digit number
                accountNumber = random.NextInt64(100000000000, 999999999999).ToString();

                // Check if the account number already exists
                isUnique = !db.Users.Any(u => u.AccountNumber == accountNumber);
            }

            return accountNumber;
        }

    }
}