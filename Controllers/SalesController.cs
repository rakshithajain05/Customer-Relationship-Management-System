using CRM.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace CRM.Controllers
{
    public class SalesController : Controller
    {
        CRMDbContext db = new CRMDbContext();

        // 🔹 LIST SALES
        public ActionResult Index()
        {
            var sales = db.Sales
                .Include(s => s.Lead)
                .Include(s => s.Product)
                .OrderByDescending(s => s.SaleDate)
                .ToList();

            return View(sales);
        }

        // 🔹 CREATE PAGE
        public ActionResult Create()
        {
            ViewBag.Leads = db.Leads.ToList();
            ViewBag.Products = db.Products.ToList();
            return View();
        }

        // 🔹 SAVE SALE
        [HttpPost]
        public ActionResult Create(Sale sale)
        {
            sale.SaleDate = DateTime.Now;

            db.Sales.Add(sale);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}