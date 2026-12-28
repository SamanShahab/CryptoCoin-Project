using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    public class AdminController : Controller
    {
		private Mydbcontext db;
		private EmailService email;
		private SmsService sms;
		private IConfiguration config;
		public AdminController(Mydbcontext mydb, EmailService e, SmsService mysms, IConfiguration cfg)
		{
			db = mydb;
			email = e;
			sms = mysms;
			config = cfg;
		}
		public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult GetCode()
        {
            try
            {
                var id = HttpContext.Session.GetInt32("userid");
                var user = db.Users.FirstOrDefault(a => a.Id == id);
                if (user == null) return Json(new { success = false, error = "Not logged in" });
                var code = new Random().Next(1000, 9999);
                string smsErr = null;
                try { sms.SendSms(user.Contact, $"Your OTP code is: {code}"); } catch (Exception ex) { smsErr = ex.Message; }
                string emailErr = null;
                try { emailErr = email.SendEmail(user.Email, "Your OTP Code", $"Your OTP code is: {code}"); } catch (Exception ex) { emailErr = ex.Message; }
                db.Transaction.Add(new TransactionModel() { BankName = "", AccountNumber = "", SenderAccountNumber = user.AccountNumber, Reason = "", Amount = 0, Code = code, Date = DateTime.UtcNow });
                db.SaveChanges();
                return Json(new { success = true, code = code });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.InnerException?.Message ?? ex.Message });
            }
        }

		public IActionResult Users()
		{
			var users = db.Users.ToList();
			return View(users);
		}

		public IActionResult UserTransactions(int id)
		{
			var user = db.Users.FirstOrDefault(u => u.Id == id);
			if (user == null) return RedirectToAction("Users");
			var txns = db.Transaction
				.Where(t => (t.SenderAccountNumber == user.AccountNumber || t.AccountNumber == user.AccountNumber) && t.Amount > 0)
				.OrderByDescending(t => t.Date)
				.ToList();
			var allUsers = db.Users.ToList();
			ViewBag.TargetUser = user;
			ViewBag.AllUsers = allUsers;
			return View(txns);
		}

		public IActionResult AddUser() => View();

		[HttpPost]
		public IActionResult AddUser(UsersModel user)
		{
			if (ModelState.IsValid)
			{
				var exists = db.Users.FirstOrDefault(a => a.Email == user.Email);
				if (exists != null)
				{
					ModelState.AddModelError("Email", "Email already taken");
					return View(user);
				}
				var hasher = new PasswordHasher<UsersModel>();
				user.Password = hasher.HashPassword(user, user.Password);
				user.AccountNumber = GenerateUniqueAccountNumber();
				user.Balance = user.Balance ?? 0;
				user.Status = string.IsNullOrEmpty(user.Status) ? "User" : user.Status;
				db.Users.Add(user);
				db.SaveChanges();
				return RedirectToAction("Users");
			}
			return View(user);
		}

		public IActionResult EditUser(int id)
		{
			var user = db.Users.FirstOrDefault(a => a.Id == id);
			if (user == null) return RedirectToAction("Users");
			return View(user);
		}

		[HttpPost]
		public IActionResult EditUser(UsersModel user)
		{
			var existing = db.Users.FirstOrDefault(a => a.Id == user.Id);
			if (existing == null) return RedirectToAction("Users");
			existing.Name = user.Name;
			existing.Email = user.Email;
			existing.Contact = user.Contact;
			existing.Gender = user.Gender;
			existing.PostalCode = user.PostalCode;
			existing.Address = user.Address;
			existing.Status = user.Status;
			existing.Balance = user.Balance;
			if (!string.IsNullOrEmpty(user.Password))
			{
				var hasher = new PasswordHasher<UsersModel>();
				existing.Password = hasher.HashPassword(existing, user.Password);
			}
			db.Users.Update(existing);
			db.SaveChanges();
			return RedirectToAction("Users");
		}

		public IActionResult DeleteUser(int id)
		{
			var user = db.Users.FirstOrDefault(a => a.Id == id);
			if (user != null)
			{
				db.Users.Remove(user);
				db.SaveChanges();
			}
			return RedirectToAction("Users");
		}

		public IActionResult AddBalance() => View();

		[HttpPost]
		public IActionResult AddBalance(UsersModel bal)
		{
			var user = db.Users.FirstOrDefault(a => a.AccountNumber == bal.AccountNumber);
			if (user != null)
			{
				user.Balance = user.Balance + bal.Balance;
				db.Users.Update(user);
				db.SaveChanges();
				try { sms.SendSms(user.Contact, $"{bal.Balance} is credited to your account"); } catch { }
				ViewBag.msg = "Balance Added Successfully";
				return View();
			}
			else
			{
				ModelState.AddModelError("AccountNumber", "Invalid Account Number");
				return View(bal);
			}
		}

		private string GenerateUniqueAccountNumber()
		{
			string accountNumber = "";
			bool isUnique = false;
			Random random = new Random();
			while (!isUnique)
			{
				accountNumber = random.NextInt64(100000000000, 999999999999).ToString();
				isUnique = !db.Users.Any(u => u.AccountNumber == accountNumber);
			}
			return accountNumber;
		}
	}
}
