using System.Collections.Generic;

namespace CRM.Models
{
    public class ReportVM
    {
        // 🔹 Summary
        public int TotalLeads { get; set; }
        public int ColdLeads { get; set; }
        public int WarmLeads { get; set; }
        public int HotLeads { get; set; }
        public int OverdueFollowUps { get; set; }

        // 🔹 Follow-up Table
        public List<FollowUpVM> FollowUps { get; set; }

        // 🔹 Product Report
        public List<ProductReportVM> ProductReports { get; set; }
    }

    public class FollowUpVM
    {
        public string CustomerName { get; set; }
        public string NextAction { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }
    }

    public class ProductReportVM
    {
        public string ProductName { get; set; }
        public int LeadCount { get; set; }
    }
}