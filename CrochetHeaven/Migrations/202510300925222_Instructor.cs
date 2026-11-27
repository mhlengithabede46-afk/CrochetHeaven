namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Instructor : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.LessonSteps", "CreatedByID", c => c.Int(nullable: false));
            AddColumn("dbo.LessonSteps", "DateAdded", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.LessonSteps", "DateAdded");
            DropColumn("dbo.LessonSteps", "CreatedByID");
        }
    }
}
