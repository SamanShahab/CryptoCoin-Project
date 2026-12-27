using Microsoft.AspNetCore.Mvc;
using System.Transactions;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    public class AdminController : Controller
    {
		private Mydbcontext db;
		private EmailService email;
		private SmsService sms;
		public AdminController(Mydbcontext mydb, EmailService e, SmsService mysms)
		{
			db = mydb;
			email = e;
			sms = mysms;
		}
		public IActionResult Index()
        {
            return View();
        }
       
        public IActionResult GetCode()
        {
            var id = HttpContext.Session.GetInt32("userid");
            var user = db.Users.FirstOrDefault(a=>a.Id == id);
            var code = new Random().Next(1000,9999);
            try { sms.SendSms(user.Contact, $"Your OTP code is: {code}"); } catch { }
            try { email.SendEmail(user.Email, "Your OTP Code", $"Your OTP code is: <b>{code}</b>"); } catch { }
            TransactionModel tran = new TransactionModel() { 
            BankName="",
            AccountNumber=user.AccountNumber,
            Reason="",
            Amount=0,
            Code=code,
            Date=DateTime.Now,
            };
            db.Transaction.Add(tran);
            db.SaveChanges();
            return Json(new { success = true });
        }

		public IActionResult Users()
		{
			var users = db.Users.ToList();
			return View(users);
		}

		public IActionResult AddBalance()
		{
			return View();
		}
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
				return View(user);
			}

		}
	}
}
   