namespace CRM.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSalesTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
        "dbo.Sales",
        c => new
        {
            Id = c.Int(nullable: false, identity: true),
            LeadId = c.Int(nullable: false),
            ProductId = c.Int(nullable: false),
            Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
            SaleDate = c.DateTime(nullable: false),
        })
        .PrimaryKey(t => t.Id)
        .ForeignKey("dbo.Leads", t => t.LeadId, cascadeDelete: true)
        .ForeignKey("dbo.Products", t => t.ProductId, cascadeDelete: true)
        .Index(t => t.LeadId)
        .Index(t => t.ProductId);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Sales", "ProductId", "dbo.Products");
            DropForeignKey("dbo.Sales", "LeadId", "dbo.Leads");
            DropIndex("dbo.Sales", new[] { "ProductId" });
            DropIndex("dbo.Sales", new[] { "LeadId" });
            DropTable("dbo.Sales");
        }
    }
}
