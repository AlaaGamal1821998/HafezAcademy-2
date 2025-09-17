namespace lec2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Dataa2 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Data2",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        Learn = c.String(nullable: false),
                        Phone = c.String(),
                        Phone2 = c.String(nullable: false),
                        Mohfza = c.String(nullable: false),
                        Mdina = c.String(nullable: false),
                        IqamaHalia = c.String(nullable: false),
                        Nationality = c.String(nullable: false),
                        BirthDay = c.String(nullable: false),
                        DataGratuate = c.String(nullable: false),
                        Gmaa = c.String(nullable: false),
                        Colluge = c.String(nullable: false),
                        Kbra = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Data2");
        }
    }
}
