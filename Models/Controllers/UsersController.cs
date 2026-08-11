using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using CRM.Models;

namespace CRM.Controllers
{
    public class UsersController : Controller
    {
        CRMDbContext db = new CRMDbContext();

        // 🔹 USER LIST + STATUS FILTER
        public ActionResult Index(string status)
        {
            var users = db.Users
                .Include(u => u.Product)
                .AsQueryable();

            // FILTER
            if (!string.IsNullOrEmpty(status))
            {
                users = users.Where(u => u.Status == status);
            }

            ViewBag.SelectedStatus = status;

            return View(users.ToList());
        }

        // 🔹 OPEN CREATE PAGE
        public ActionResult Create()
        {
            ViewBag.Products = new SelectList(
                db.Products,
                "Id",
                "Name"
            );

            return View();
        }

        // 🔹 SAVE USER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Products = new SelectList(
                db.Products,
                "Id",
                "Name"
            );

            return View(user);
        }
    }
}