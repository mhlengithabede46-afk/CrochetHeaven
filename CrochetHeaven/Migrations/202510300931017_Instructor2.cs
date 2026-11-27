namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Instructor2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.LessonSteps", "StepGroup", c => c.String());
            AddColumn("dbo.LessonSteps", "StepCategory", c => c.String());
            DropColumn("dbo.LessonSteps", "CreatedByID");
        }
        
        public override void Down()
        {
            AddColumn("dbo.LessonSteps", "CreatedByID", c => c.Int(nullable: false));
            DropColumn("dbo.LessonSteps", "StepCategory");
            DropColumn("dbo.LessonSteps", "StepGroup");
        }
    }
}
