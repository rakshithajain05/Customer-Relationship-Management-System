using System;
using System.Collections.Generic;

namespace CRM.Models
{
    public class DashboardVM
    {
        // 🔹 Activity Fields
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public string Status { get; set; }
        public string Details { get; set; }
        public string NextAction { get; set; }
        public DateTime ActivityDate { get; set; }

        // 🔹 FollowUp
        public string Date { get; set; }

        // 🔥 IMPORTANT LISTS (THIS FIXES YOUR ERROR)
        public List<DashboardVM> Activities { get; set; }
        public List<DashboardVM> RecentLeads { get; set; }
        public List<DashboardVM> FollowUps { get; set; }
    }
}