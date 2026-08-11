namespace CRM.Models
{
    public class LeadViewModel
    {
        public int Id { get; set; }

        public string CustomerName { get; set; }
        public string BusinessType { get; set; }

        // 🔥 THIS WAS MISSING
        public string ProductName { get; set; }

        public string Area { get; set; }
        public string Status { get; set; }
        public string NextAction { get; set; }

        public int ActivityCount { get; set; }
    }
}