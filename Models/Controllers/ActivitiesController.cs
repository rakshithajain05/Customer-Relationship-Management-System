using System;
using System.Linq;
using System.Web.Mvc;
using CRM.Models;

namespace CRM.Controllers
{
    public class ActivitiesController : Controller
    {
        CRMDbContext db = new CRMDbContext();

        public ActionResult Index(int leadId)
        {
            var activities = db.Activities
                .Where(a => a.LeadId == leadId)
                .ToList();

            ViewBag.LeadId = leadId;

            return View(activities);
        }

        public ActionResult Create(int leadId)
        {
            ViewBag.LeadId = leadId;
            return View();
        }

        [HttpPost]
        public ActionResult Create(Activity activity)
        {
            activity.ActivityDate = DateTime.Now;

            db.Activities.Add(activity);
            db.SaveChanges();

            return RedirectToAction("Index", new { leadId = activity.LeadId });
            var lead = db.Leads.Find(activity.LeadId);

            // update next action automatically
            lead.NextAction = activity.NextAction;

            // optional: push follow-up date forward (simple logic)
            lead.NextFollowUpDate = DateTime.Now.AddDays(1);

            db.SaveChanges();
        }
    }
}