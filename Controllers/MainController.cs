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
            var trans = db.Transaction.Where(a => a.AccountNumber == data.AccountNumber).ToList();
            DataViewModel model = new DataViewModel() {
            user=data,
            trans= trans,

            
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
            var userdata = db.Users.FirstOrDefault(a => a.AccountNumber == user.AccountNumber);
            if (userdata != null)
            {
                if (userdata.Balance < user.Amount)
                {
                    ModelState.AddModelError("Amount", "insuficaient balance ");
                    return View(user);
                }

                userdata.Balance = userdata.Balance - user.Amount;

                var trans = db.Transaction.FirstOrDefault(a => a.AccountNumber == user.AccountNumber && a.Code == user.Code);
                if (trans != null)
                {
                    trans.BankName = user.BankName;
                    trans.Reason = user.Reason;
                    trans.Amount = user.Amount;
                    db.Transaction.Update(trans);
                    db.SaveChanges();
                }


                db.Users.Update(userdata);
                db.SaveChanges();
                return RedirectToAction("NewTransaction", "Main");
            }
            else
            {
                ModelState.AddModelError("AccountNumber", "Invalid Account Number");
                return View(user);
            }

        }
    }
}
