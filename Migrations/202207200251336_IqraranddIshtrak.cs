namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IqraranddIshtrak : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Iqrars",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Hour1 = c.String(nullable: false),
                        Hour2 = c.String(nullable: false),
                        Day = c.String(nullable: false),
                        Date = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Ishtraks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        DateOfbirth = c.String(nullable: false),
                        PermanentResidence = c.String(nullable: false),
                        TemporaryResidence = c.String(nullable: false),
                        Nationality = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        TeleWatts = c.String(nullable: false),
                        University = c.String(nullable: false),
                        College = c.String(nullable: false),
                        GraduationYear = c.String(nullable: false),
                        CourseType = c.String(nullable: false),
                        Crtificate = c.String(nullable: false),
                        NoYearExprenice = c.String(nullable: false),
                        Name2 = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Ishtraks");
            DropTable("dbo.Iqrars");
        }
    }
}
