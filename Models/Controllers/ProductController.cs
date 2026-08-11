using System.Linq;
using System.Web.Mvc;
using CRM.Models;
using System.Data.Entity;

namespace CRM.Controllers
{
    public class ProductController : Controller
    {
        CRMDbContext db = new CRMDbContext();

        // 🔹 SHOW PRODUCTS
        public ActionResult Index()
        {
            var products = db.Products
                .Include(p => p.ProductFamily)
                .OrderByDescending(p => p.Id)
                .ToList();

            return View(products);
        }

        // 🔹 OPEN CREATE PAGE
        public ActionResult Create()
        {
            ViewBag.ProductFamilies = new SelectList(
                db.ProductFamilies,
                "Id",
                "Name"
            );

            return View();
        }

        // 🔹 SAVE PRODUCT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.ProductFamilies = new SelectList(
                db.ProductFamilies,
                "Id",
                "Name",
                product.ProductFamilyId
            );

            return View(product);
        }
    }
}