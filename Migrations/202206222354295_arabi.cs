namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class arabi : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Comments", "Phone", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Comments", "Phone", c => c.String(nullable: false));
        }
    }
}
