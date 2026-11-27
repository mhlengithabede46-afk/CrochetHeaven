namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Lesson1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UserLessons", "DateCompleted", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.UserLessons", "DateCompleted");
        }
    }
}
