namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Contact : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Data", newName: "Contacts");
            AlterColumn("dbo.Contacts", "Learn", c => c.String());
            AlterColumn("dbo.Contacts", "Phone", c => c.String(nullable: false));
            DropColumn("dbo.Contacts", "Mohfza");
            DropColumn("dbo.Contacts", "Mdina");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Contacts", "Mdina", c => c.String(nullable: false));
            AddColumn("dbo.Contacts", "Mohfza", c => c.String(nullable: false));
            AlterColumn("dbo.Contacts", "Phone", c => c.String());
            AlterColumn("dbo.Contacts", "Learn", c => c.String(nullable: false));
            RenameTable(name: "dbo.Contacts", newName: "Data");
        }
    }
}
