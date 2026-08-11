using System.Data.Entity;
using CRM.Models;

namespace CRM.Models
{
    public class CRMDbContext : DbContext
    {
        static CRMDbContext()
        {
            Database.SetInitializer<CRMDbContext>(null);
        }

        public CRMDbContext() : base("CRMConnection") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Lead> Leads { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductFamily> ProductFamilies { get; set; }
        public DbSet<Sale> Sales { get; set; }
    }
}