namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NewContact : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Contacts", "Message", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Contacts", "Message");
        }
    }
}
