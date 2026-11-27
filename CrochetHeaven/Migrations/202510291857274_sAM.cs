namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class sAM : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Lessons",
                c => new
                    {
                        LessonID = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 100),
                        Description = c.String(nullable: false, maxLength: 500),
                        DifficultyLevel = c.String(nullable: false),
                        VideoUrl = c.String(maxLength: 200),
                        ThumbnailUrl = c.String(maxLength: 200),
                        DateAdded = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.LessonID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Lessons");
        }
    }
}
