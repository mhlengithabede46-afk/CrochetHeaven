namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateLessonModel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.LessonSteps",
                c => new
                    {
                        LessonStepID = c.Int(nullable: false, identity: true),
                        LessonID = c.Int(nullable: false),
                        StepTitle = c.String(),
                        StepDescription = c.String(),
                        StepOrder = c.Int(nullable: false),
                        ImageUrl = c.String(),
                        VideoSnippet = c.String(),
                        IsMandatory = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.LessonStepID)
                .ForeignKey("dbo.Lessons", t => t.LessonID, cascadeDelete: true)
                .Index(t => t.LessonID);
            
            CreateTable(
                "dbo.UserLessonProgresses",
                c => new
                    {
                        UserLessonProgressID = c.Int(nullable: false, identity: true),
                        UserID = c.Int(nullable: false),
                        LessonStepID = c.Int(nullable: false),
                        IsCompleted = c.Boolean(nullable: false),
                        CompletedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.UserLessonProgressID);
            
            AddColumn("dbo.Lessons", "CreatedByID", c => c.Int(nullable: false));
            AlterColumn("dbo.Lessons", "Title", c => c.String());
            AlterColumn("dbo.Lessons", "Description", c => c.String());
            AlterColumn("dbo.Lessons", "DifficultyLevel", c => c.String());
            AlterColumn("dbo.Lessons", "VideoUrl", c => c.String());
            DropColumn("dbo.Lessons", "ThumbnailUrl");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Lessons", "ThumbnailUrl", c => c.String(maxLength: 200));
            DropForeignKey("dbo.LessonSteps", "LessonID", "dbo.Lessons");
            DropIndex("dbo.LessonSteps", new[] { "LessonID" });
            AlterColumn("dbo.Lessons", "VideoUrl", c => c.String(maxLength: 200));
            AlterColumn("dbo.Lessons", "DifficultyLevel", c => c.String(nullable: false));
            AlterColumn("dbo.Lessons", "Description", c => c.String(nullable: false, maxLength: 500));
            AlterColumn("dbo.Lessons", "Title", c => c.String(nullable: false, maxLength: 100));
            DropColumn("dbo.Lessons", "CreatedByID");
            DropTable("dbo.UserLessonProgresses");
            DropTable("dbo.LessonSteps");
        }
    }
}
