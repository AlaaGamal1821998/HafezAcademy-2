namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Timer : DbMigration
    {
        public override void Up()
        {
            DropTable("dbo.Quizs");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Quizs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        Learn = c.String(nullable: false),
                        Phone = c.String(),
                        Mohfza = c.String(nullable: false),
                        Mdina = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
    }
}
