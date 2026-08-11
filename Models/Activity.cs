using System;

namespace CRM.Models
{
    public class Activity
    {
        public int Id { get; set; }

        public int LeadId { get; set; }

        public DateTime ActivityDate { get; set; }

        public string Details { get; set; }

        public string NextAction { get; set; }

        public virtual Lead Lead { get; set; }
    }
}