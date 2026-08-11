
using CRM.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;


namespace CRM.Controllers
{
    public class LeadsController : Controller
    {
        CRMDbContext db = new CRMDbContext();

        // 🔥 SHOW ALL LEADS (FIXED)
        public ActionResult Index()
        {
            var leads = db.Leads
                .Include(l => l.Product) // 🔥 IMPORTANT
                .Select(l => new LeadViewModel
                {
                    Id = l.Id,
                    CustomerName = l.CustomerName,
                    BusinessType = l.BusinessType,

                    // 🔥 FIX HERE
                    ProductName = l.Product != null ? l.Product.Name : "",

                    Area = l.Area,
                    Status = l.Status,
                    NextAction = l.NextAction,

                    ActivityCount = db.Activities.Count(a => a.LeadId == l.Id)
                }).ToList();

            return View(leads);
        }

        // 🔹 OPEN CREATE PAGE
        public ActionResult Create()
        {
            ViewBag.Products = db.Products.ToList(); // 🔥 for dropdown (next step)
            return View();
        }

        // 🔹 SAVE LEAD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Lead lead)
        {
            if (ModelState.IsValid)
            {
                lead.CreatedDate = DateTime.Now;

                if (lead.StartDate == default(DateTime))
                {
                    lead.StartDate = DateTime.Now;
                }

                db.Leads.Add(lead);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Products = db.Products.ToList();
            return View(lead);
        }

        // 🔥 EDIT LEAD
        public ActionResult Edit(int id)
        {
            var lead = db.Leads.Find(id);
            ViewBag.Products = db.Products.ToList();
            return View(lead);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Lead lead)
        {
            if (ModelState.IsValid)
            {
                // 🔥 FIX INVALID DATES
                if (lead.StartDate == default(DateTime))
                {
                    lead.StartDate = DateTime.Now;
                }

                if (lead.CreatedDate == default(DateTime))
                {
                    lead.CreatedDate = DateTime.Now;
                }

                db.Entry(lead).State = EntityState.Modified;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Products = db.Products.ToList();

            return View(lead);
        }

        // 🔥 DELETE LEAD
        public ActionResult Delete(int id)
        {
            var lead = db.Leads.Find(id);

            if (lead != null)
            {
                db.Leads.Remove(lead);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}