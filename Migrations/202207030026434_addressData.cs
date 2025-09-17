namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addressData : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Data", "Mohfza", c => c.String(nullable: false));
            AddColumn("dbo.Data", "Mdina", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Data", "Mdina");
            DropColumn("dbo.Data", "Mohfza");
        }
    }
}
