namespace CRM.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }

        public decimal BT { get; set; }
        public decimal DealerPriceBT { get; set; }
        public decimal EndUserPriceBT { get; set; }
        public decimal TopPriceBT { get; set; }

        public int ProductFamilyId { get; set; }
        public virtual ProductFamily ProductFamily { get; set; }
    }
}