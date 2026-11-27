namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LessonCode4 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UserLessonProgresses", "LessonID", c => c.Int(nullable: false));
            AddColumn("dbo.UserLessonProgresses", "StepOrder", c => c.Int(nullable: false));
            AddColumn("dbo.UserLessonProgresses", "TimeSpentMinutes", c => c.Double());
            AddColumn("dbo.UserLessonProgresses", "Notes", c => c.String());
            AlterColumn("dbo.UserLessonProgresses", "LessonStepID", c => c.Int());
            CreateIndex("dbo.UserLessonProgresses", "LessonStepID");
            CreateIndex("dbo.UserLessonProgresses", "LessonID");
            AddForeignKey("dbo.UserLessonProgresses", "LessonID", "dbo.Lessons", "LessonID", cascadeDelete: true);
            AddForeignKey("dbo.UserLessonProgresses", "LessonStepID", "dbo.LessonSteps", "LessonStepID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.UserLessonProgresses", "LessonStepID", "dbo.LessonSteps");
            DropForeignKey("dbo.UserLessonProgresses", "LessonID", "dbo.Lessons");
            DropIndex("dbo.UserLessonProgresses", new[] { "LessonID" });
            DropIndex("dbo.UserLessonProgresses", new[] { "LessonStepID" });
            AlterColumn("dbo.UserLessonProgresses", "LessonStepID", c => c.Int(nullable: false));
            DropColumn("dbo.UserLessonProgresses", "Notes");
            DropColumn("dbo.UserLessonProgresses", "TimeSpentMinutes");
            DropColumn("dbo.UserLessonProgresses", "StepOrder");
            DropColumn("dbo.UserLessonProgresses", "LessonID");
        }
    }
}
