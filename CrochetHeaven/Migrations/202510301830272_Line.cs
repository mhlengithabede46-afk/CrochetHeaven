namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Line : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.LiveLessonSessions", "Platform", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.LiveLessonSessions", "Platform");
        }
    }
}
