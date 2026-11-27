namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Instructor5 : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UserLessons", "UserID");
            CreateIndex("dbo.UserLessons", "LessonID");
            AddForeignKey("dbo.UserLessons", "LessonID", "dbo.Lessons", "LessonID", cascadeDelete: true);
            AddForeignKey("dbo.UserLessons", "UserID", "dbo.Users", "UserID", cascadeDelete: true);
            DropColumn("dbo.UserLessons", "ProgressNotes");
        }
        
        public override void Down()
        {
            AddColumn("dbo.UserLessons", "ProgressNotes", c => c.String());
            DropForeignKey("dbo.UserLessons", "UserID", "dbo.Users");
            DropForeignKey("dbo.UserLessons", "LessonID", "dbo.Lessons");
            DropIndex("dbo.UserLessons", new[] { "LessonID" });
            DropIndex("dbo.UserLessons", new[] { "UserID" });
        }
    }
}
