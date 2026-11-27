namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Lesson : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UserLessons",
                c => new
                    {
                        UserLessonID = c.Int(nullable: false, identity: true),
                        UserID = c.Int(nullable: false),
                        LessonID = c.Int(nullable: false),
                        DateJoined = c.DateTime(nullable: false),
                        IsCompleted = c.Boolean(nullable: false),
                        ProgressNotes = c.String(),
                    })
                .PrimaryKey(t => t.UserLessonID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.UserLessons");
        }
    }
}
