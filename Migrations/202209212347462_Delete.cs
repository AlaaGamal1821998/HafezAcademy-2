namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Delete : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Kobons", "RoleID", "dbo.Roles");
            DropIndex("dbo.Kobons", new[] { "RoleID" });
            DropTable("dbo.Kobons");
        }
        
        public override void Down()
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
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.Kobons", "RoleID");
            AddForeignKey("dbo.Kobons", "RoleID", "dbo.Roles", "Id", cascadeDelete: true);
        }
    }
}
