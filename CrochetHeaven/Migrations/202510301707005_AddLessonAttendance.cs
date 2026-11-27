namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddLessonAttendance : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.LessonAttendances",
                c => new
                    {
                        LessonAttendanceID = c.Int(nullable: false, identity: true),
                        LessonID = c.Int(nullable: false),
                        UserID = c.Int(nullable: false),
                        ProgressPercent = c.Double(nullable: false),
                        IsCompleted = c.Boolean(nullable: false),
                        LastUpdated = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.LessonAttendanceID)
                .ForeignKey("dbo.Lessons", t => t.LessonID, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.UserID, cascadeDelete: true)
                .Index(t => t.LessonID)
                .Index(t => t.UserID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.LessonAttendances", "UserID", "dbo.Users");
            DropForeignKey("dbo.LessonAttendances", "LessonID", "dbo.Lessons");
            DropIndex("dbo.LessonAttendances", new[] { "UserID" });
            DropIndex("dbo.LessonAttendances", new[] { "LessonID" });
            DropTable("dbo.LessonAttendances");
        }
    }
}
