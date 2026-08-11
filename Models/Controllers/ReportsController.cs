using CRM.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace CRM.Controllers
{
    public class ReportsController : Controller
    {
        CRMDbContext db = new CRMDbContext();

        // 🔒 ADMIN ACCESS CHECK
        private bool IsAdmin()
        {
            return Session["Role"] != null &&
                   Session["Role"].ToString() == "Admin";
        }

        // 🔹 REPORTS PAGE
        public ActionResult Index(DateTime? startDate,
                                  DateTime? endDate)
        {
            // 🔒 BLOCK NORMAL USERS
            if (!IsAdmin())
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard"
                );
            }

            var today = DateTime.Today;

            // DEFAULT LAST 7 DAYS
            startDate = startDate ?? today.AddDays(-6);
            endDate = endDate ?? today;

            ViewBag.StartDate =
                startDate.Value.ToString("yyyy-MM-dd");

            ViewBag.EndDate =
                endDate.Value.ToString("yyyy-MM-dd");

            var model = new ReportVM();

            // LEADS SUMMARY
            model.TotalLeads = db.Leads.Count();

            model.ColdLeads =
                db.Leads.Count(l => l.Status == "Cold");

            model.WarmLeads =
                db.Leads.Count(l => l.Status == "Warm");

            model.HotLeads =
                db.Leads.Count(l => l.Status == "Hot");

            model.OverdueFollowUps = db.Leads
                .Count(l =>
                    l.NextFollowUpDate != null &&
                    l.NextFollowUpDate < today);

            // SALES FILTER
            var salesQuery = db.Sales.Where(s =>
                DbFunctions.TruncateTime(s.SaleDate) >= startDate &&
                DbFunctions.TruncateTime(s.SaleDate) <= endDate
            );

            ViewBag.TotalSales = salesQuery.Count();

            ViewBag.TotalRevenue = salesQuery.Any()
                ? salesQuery.Sum(s => s.Amount)
                : 0;

            // FOLLOW UPS
            model.FollowUps = db.Leads
                .Where(l => l.NextFollowUpDate != null)
                .OrderBy(l => l.NextFollowUpDate)
                .Take(5)
                .ToList()
                .Select(l => new FollowUpVM
                {
                    CustomerName = l.CustomerName,
                    NextAction = l.NextAction,

                    Date = l.NextFollowUpDate
                        .Value
                        .ToString("dd MMM yyyy"),

                    Status = l.NextFollowUpDate < today
                        ? "Overdue"
                        : l.NextFollowUpDate == today
                            ? "Today"
                            : "Upcoming"
                }).ToList();

            // PRODUCT PERFORMANCE
            model.ProductReports = salesQuery
                .Include(s => s.Product)
                .GroupBy(s => s.Product.Name)
                .Select(g => new ProductReportVM
                {
                    ProductName = g.Key,
                    LeadCount = g.Count()
                }).ToList();

            return View(model);
        }

        // 🔹 EXPORT EXCEL
        public ActionResult Export()
        {
            // 🔒 BLOCK NORMAL USERS
            if (!IsAdmin())
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard"
                );
            }

            var data = db.Sales
                .Include(s => s.Product)
                .Include(s => s.Lead)
                .Select(s => new
                {
                    Customer = s.Lead.CustomerName,
                    Product = s.Product.Name,
                    Amount = s.Amount,
                    Date = s.SaleDate
                }).ToList();

            GridView grid = new GridView();

            grid.DataSource = data;
            grid.DataBind();

            Response.ClearContent();
            Response.Buffer = true;

            Response.AddHeader(
                "content-disposition",
                "attachment; filename=SalesReport.xls"
            );

            Response.ContentType =
                "application/ms-excel";

            StringWriter sw = new StringWriter();

            HtmlTextWriter htw =
                new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());

            Response.Flush();
            Response.End();

            return View("Index");
        }
    }
}