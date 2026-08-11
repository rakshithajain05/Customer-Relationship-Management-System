using System;
using System.ComponentModel.DataAnnotations;

namespace CRM.Models
{
    public class Lead
    {
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; }

        public string BusinessType { get; set; }

        // ❌ REMOVE old string Product
        // public string Product { get; set; }

        // ✅ NEW (RELATION WITH PRODUCT)
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public string Area { get; set; }

        public DateTime StartDate { get; set; }

        public string DiscussionDetails { get; set; }

        public string NextAction { get; set; }

        public string Status { get; set; } // Cold / Warm / Hot

        public DateTime CreatedDate { get; set; }

        // 🔥 FOLLOW-UP SYSTEM
        public DateTime? NextFollowUpDate { get; set; }
    }
}