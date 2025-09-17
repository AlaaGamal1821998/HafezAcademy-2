namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class model1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.model1",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        AnswerForQ1 = c.String(nullable: false),
                        AnswerForQ2 = c.String(nullable: false),
                        AnswerForQ3 = c.String(nullable: false),
                        AnswerForQ4 = c.String(nullable: false),
                        AnswerForQ5 = c.String(nullable: false),
                        AnswerForQ6 = c.String(nullable: false),
                        AnswerForQ7 = c.String(nullable: false),
                        AnswerForQ8 = c.String(nullable: false),
                        AnswerForQ9 = c.String(nullable: false),
                        AnswerForQ10 = c.String(nullable: false),
                        AnswerForQ11 = c.String(nullable: false),
                        AnswerForQ12 = c.String(nullable: false),
                        AnswerForQ13 = c.String(nullable: false),
                        AnswerForQ14 = c.String(nullable: false),
                        AnswerForQ15 = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.model1");
        }
    }
}
