namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _233730 : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.LiveLessonSessions", "Platform");
        }
        
        public override void Down()
        {
            AddColumn("dbo.LiveLessonSessions", "Platform", c => c.String());
        }
    }
}
