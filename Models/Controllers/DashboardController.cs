using CRM.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Collections.Generic;

namespace CRM.Controllers
{
    public class DashboardController : Controller
    {
        CRMDbContext db = new CRMDbContext();

        public ActionResult Index(DateTime? startDate, DateTime? endDate)
        {
            var today = DateTime.Today;

            // 🔥 DEFAULT DATE RANGE (LAST 7 DAYS)
            startDate = startDate ?? today.AddDays(-6);
            endDate = endDate ?? today;

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");

            var model = new DashboardVM();

            // 🔹 LEAD KPIs
            ViewBag.TotalLeads = db.Leads.Count();
            ViewBag.ColdLeads = db.Leads.Count(l => l.Status == "Cold");
            ViewBag.WarmLeads = db.Leads.Count(l => l.Status == "Warm");
            ViewBag.HotLeads = db.Leads.Count(l => l.Status == "Hot");

            // 🔥 SALES FILTER QUERY (OPTIMIZED)
            var salesQuery = db.Sales.Where(s =>
                DbFunctions.TruncateTime(s.SaleDate) >= startDate &&
                DbFunctions.TruncateTime(s.SaleDate) <= endDate
            );

            // 🔥 SALES KPIs
            ViewBag.TotalSales = salesQuery.Count();

            ViewBag.TotalRevenue = salesQuery.Any()
                ? salesQuery.Sum(s => s.Amount)
                : 0;

            ViewBag.TodayRevenue = db.Sales
                .Where(s => DbFunctions.TruncateTime(s.SaleDate) == today)
                .Select(s => (decimal?)s.Amount)
                .Sum() ?? 0;

            // 🔥 ACTIVITIES
            model.Activities = db.Activities
                .Include(a => a.Lead)
                .Include(a => a.Lead.Product)
                .OrderByDescending(a => a.ActivityDate)
                .Take(5)
                .ToList()
                .Select(a => new DashboardVM
                {
                    CustomerName = a.Lead.CustomerName,
                    ProductName = a.Lead.Product != null ? a.Lead.Product.Name : "No Product",
                    Status = a.Lead.Status,
                    Details = a.Details,
                    NextAction = a.NextAction,
                    ActivityDate = a.ActivityDate
                }).ToList();

            // 🔥 RECENT LEADS
            model.RecentLeads = db.Leads
                .Include(l => l.Product)
                .OrderByDescending(l => l.CreatedDate)
                .Take(5)
                .ToList()
                .Select(l => new DashboardVM
                {
                    CustomerName = l.CustomerName,
                    ProductName = l.Product != null ? l.Product.Name : "No Product",
                    Status = l.Status,
                    NextAction = l.NextAction
                }).ToList();

            // 🔥 FOLLOW UPS
            model.FollowUps = db.Leads
                .Where(l => l.NextFollowUpDate != null)
                .OrderBy(l => l.NextFollowUpDate)
                .Take(5)
                .ToList()
                .Select(l => new DashboardVM
                {
                    CustomerName = l.CustomerName,
                    NextAction = l.NextAction,
                    Date = l.NextFollowUpDate.Value.ToString("dd MMM yyyy"),
                    Status = l.NextFollowUpDate < today ? "Overdue"
                           : l.NextFollowUpDate == today ? "Today"
                           : "Upcoming"
                }).ToList();

            // 🔥 REVENUE CHART (DATE FILTER BASED)
            var days = Enumerable.Range(0, (endDate.Value - startDate.Value).Days + 1)
                .Select(i => startDate.Value.AddDays(i))
                .ToList();

            var revenueData = days.Select(date => new
            {
                Date = date.ToString("dd MMM"),
                Amount = db.Sales
                    .Where(s => DbFunctions.TruncateTime(s.SaleDate) == date)
                    .Select(s => (decimal?)s.Amount)
                    .Sum() ?? 0
            }).ToList();

            ViewBag.RevenueLabels = revenueData.Select(x => x.Date).ToList();
            ViewBag.RevenueValues = revenueData.Select(x => x.Amount).ToList();

            // 🔥 LEAD STATUS CHART
            ViewBag.LeadStatusLabels = new[] { "Cold", "Warm", "Hot" };
            ViewBag.LeadStatusValues = new[]
            {
                db.Leads.Count(l => l.Status == "Cold"),
                db.Leads.Count(l => l.Status == "Warm"),
                db.Leads.Count(l => l.Status == "Hot")
            };

            // 🔥 PRODUCT PERFORMANCE
            var productData = salesQuery
                .Include(s => s.Product)
                .GroupBy(s => s.Product.Name)
                .Select(g => new
                {
                    Product = g.Key,
                    Total = g.Sum(x => x.Amount)
                })
                .ToList();

            ViewBag.ProductLabels = productData.Select(x => x.Product).ToList();
            ViewBag.ProductValues = productData.Select(x => x.Total).ToList();

            return View(model);
        }
    }
}