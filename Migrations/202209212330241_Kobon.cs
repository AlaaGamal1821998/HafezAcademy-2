namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Kobon : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Kobons",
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
            DropForeignKey("dbo.Kobons", "RoleID", "dbo.Roles");
            DropIndex("dbo.Kobons", new[] { "RoleID" });
            DropTable("dbo.Kobons");
        }
    }
}
