namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DiscountTableRequiredFieldsRedfined : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Discounts", "DiscountCode", c => c.String(nullable: false, maxLength: 10));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Discounts", "DiscountCode", c => c.String(maxLength: 10));
        }
    }
}
