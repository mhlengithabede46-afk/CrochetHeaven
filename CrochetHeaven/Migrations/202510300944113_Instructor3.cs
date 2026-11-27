namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Instructor3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Lessons", "Step1Title", c => c.String());
            AddColumn("dbo.Lessons", "Step1Description", c => c.String());
            AddColumn("dbo.Lessons", "Step2Title", c => c.String());
            AddColumn("dbo.Lessons", "Step2Description", c => c.String());
            AddColumn("dbo.Lessons", "Step3Title", c => c.String());
            AddColumn("dbo.Lessons", "Step3Description", c => c.String());
            AddColumn("dbo.Lessons", "Step4Title", c => c.String());
            AddColumn("dbo.Lessons", "Step4Description", c => c.String());
            AddColumn("dbo.Lessons", "Step5Title", c => c.String());
            AddColumn("dbo.Lessons", "Step5Description", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Lessons", "Step5Description");
            DropColumn("dbo.Lessons", "Step5Title");
            DropColumn("dbo.Lessons", "Step4Description");
            DropColumn("dbo.Lessons", "Step4Title");
            DropColumn("dbo.Lessons", "Step3Description");
            DropColumn("dbo.Lessons", "Step3Title");
            DropColumn("dbo.Lessons", "Step2Description");
            DropColumn("dbo.Lessons", "Step2Title");
            DropColumn("dbo.Lessons", "Step1Description");
            DropColumn("dbo.Lessons", "Step1Title");
        }
    }
}
