using System.Linq;
using System.Web.Mvc;
using CRM.Models;

namespace CRM.Controllers
{
    public class AccountController : Controller
    {
        CRMDbContext db = new CRMDbContext();

        // 🔹 LOGIN PAGE
        public ActionResult Login()
        {
            return View();
        }

        // 🔹 LOGIN CHECK
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var user = db.Users
                .FirstOrDefault(u =>
                    u.Username == username &&
                    u.Password == password);

            if (user != null)
            {
                // SESSION
                Session["User"] = user.Username;
                Session["Role"] = user.Role;
                Session["Name"] = user.Name;

                return RedirectToAction(
                    "Index",
                    "Dashboard"
                );
            }

            ViewBag.Error =
                "Invalid username or password";

            return View();
        }

        // 🔹 LOGOUT
        public ActionResult Logout()
        {
            Session.Clear();

            return RedirectToAction(
                "Login",
                "Account"
            );
        }
    }
}