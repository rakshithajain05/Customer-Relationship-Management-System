using System;

namespace CRM.Models
{
    public class Sale
    {
        public int Id { get; set; }

        public int LeadId { get; set; }
        public virtual Lead Lead { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public decimal Amount { get; set; }

        public DateTime SaleDate { get; set; }
    }
}