using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CrochetHeaven.Models;

namespace CrochetHeaven.Controllers
{
    public class AccountController : Controller
    {
        private CrochetHeavenDBCXT db = new CrochetHeavenDBCXT();

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter both email and password.";
                return View();
            }

            // ✅ Hard-coded admin login
            if (email.Equals("admin@crochet.com", StringComparison.OrdinalIgnoreCase) && password == "admin123")
            {
                Session["UserRole"] = "Admin";
                Session["FullName"] = "System Administrator";
                return RedirectToAction("Dashboard", "Admin");

            }

            // ✅ Hard-coded instructor login
            if (email.Equals("instructor@crochet.com", StringComparison.OrdinalIgnoreCase) && password == "teach123")
            {
                Session["UserRole"] = "Instructor";
                Session["FullName"] = "Instructor";
                return RedirectToAction("Dashboard", "Instructor");
            }

            // ✅ Regular user login from DB
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            Session["UserID"] = user.UserID;
            Session["FullName"] = user.FullName;
            Session["Email"] = user.Email;
            Session["UserRole"] = "User";

            return RedirectToAction("Dashboard", "Users");
        }


        // GET: Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
        [HttpPost]
        public ActionResult SimulatePayment()
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            var user = db.Users.Find(userId);
            if (user != null)
            {
                user.HasPaid = true;
                db.SaveChanges();
            }

            return new HttpStatusCodeResult(200);
        }

    }
}
