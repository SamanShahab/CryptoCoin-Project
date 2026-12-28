using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	public class MainController : Controller
	{
		private Mydbcontext db;
        public MainController(Mydbcontext mydb)
        {
            db = mydb;
        }
        public IActionResult Index()
		{
            var id = HttpContext.Session.GetInt32("userid");
            if (id == null) return RedirectToAction("Login", "Home");
            var data = db.Users.FirstOrDefault(a=>a.Id==id);
            if (data == null) return RedirectToAction("Login", "Home");
            var isAdmin = data.Status == "Admin";
            var trans = db.Transaction
                .Where(a => a.Amount > 0 && (isAdmin || a.SenderAccountNumber == data.AccountNumber || a.AccountNumber == data.AccountNumber))
                .OrderByDescending(a => a.Date)
                .ToList();
            DataViewModel model = new DataViewModel() {
            user=data,
            trans= trans,
            users= db.Users.ToList()
            };
            return View(model);
		}
		public IActionResult NewTransaction()
		{
			return View();
		}
        [HttpPost]
        public IActionResult NewTransaction(TransactionModel user)
        {
            var senderId = HttpContext.Session.GetInt32("userid");
            var sender = db.Users.FirstOrDefault(a => a.Id == senderId);
            if (sender == null) return RedirectToAction("Login", "Home");

            // recipient must be a real user
            var recipient = db.Users.FirstOrDefault(a => a.AccountNumber == user.AccountNumber);
            if (recipient == null)
            {
                ModelState.AddModelError("AccountNumber", "Account number not found");
                return View(user);
            }

            // sender cannot send to themselves
            if (sender.AccountNumber == user.AccountNumber)
            {
                ModelState.AddModelError("AccountNumber", "Cannot transfer to your own account");
                return View(user);
            }

            if (sender.Balance < user.Amount)
            {
                ModelState.AddModelError("Amount", "Insufficient balance");
                return View(user);
            }

            var trans = db.Transaction.FirstOrDefault(a => a.SenderAccountNumber == sender.AccountNumber && a.Code == user.Code);
            if (trans == null)
            {
                ModelState.AddModelError("Code", "Invalid OTP code");
                return View(user);
            }

            trans.BankName = user.BankName;
            trans.AccountNumber = user.AccountNumber;
            trans.Reason = user.Reason;
            trans.Amount = user.Amount;
            db.Transaction.Update(trans);

            sender.Balance -= user.Amount;
            recipient.Balance += user.Amount;
            db.Users.Update(sender);
            db.Users.Update(recipient);
            db.SaveChanges();

            return RedirectToAction("Index", "Main");
        }
    }
}
