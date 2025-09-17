namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Newwws : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Data", "Phone", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Data", "Phone", c => c.Int(nullable: false));
        }
    }
}
