namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Quizzz : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Quizs", "RoleID", "dbo.Roles");
            DropIndex("dbo.Quizs", new[] { "RoleID" });
            AddColumn("dbo.Quizs", "Learn", c => c.String(nullable: false));
            AddColumn("dbo.Quizs", "Phone", c => c.String());
            AddColumn("dbo.Quizs", "Mohfza", c => c.String(nullable: false));
            AddColumn("dbo.Quizs", "Mdina", c => c.String(nullable: false));
            DropColumn("dbo.Quizs", "Password");
            DropColumn("dbo.Quizs", "RoleID");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Quizs", "RoleID", c => c.Int(nullable: false));
            AddColumn("dbo.Quizs", "Password", c => c.String(nullable: false));
            DropColumn("dbo.Quizs", "Mdina");
            DropColumn("dbo.Quizs", "Mohfza");
            DropColumn("dbo.Quizs", "Phone");
            DropColumn("dbo.Quizs", "Learn");
            CreateIndex("dbo.Quizs", "RoleID");
            AddForeignKey("dbo.Quizs", "RoleID", "dbo.Roles", "Id", cascadeDelete: true);
        }
    }
}
