namespace HafezAcademy.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SecureContext : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Afterbuys",
                c => new
                    {
                        AfterbuyID = c.Int(nullable: false, identity: true),
                        AfterbuyName = c.String(nullable: false, maxLength: 150),
                    })
                .PrimaryKey(t => t.AfterbuyID);
            
            CreateTable(
                "dbo.Roles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        Password = c.String(nullable: false),
                        RoleID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Roles", t => t.RoleID, cascadeDelete: true)
                .Index(t => t.RoleID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Users", "RoleID", "dbo.Roles");
            DropIndex("dbo.Users", new[] { "RoleID" });
            DropTable("dbo.Users");
            DropTable("dbo.Roles");
            DropTable("dbo.Afterbuys");
        }
    }
}
