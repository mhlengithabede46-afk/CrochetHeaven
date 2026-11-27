namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _233731 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.LiveLessonAttendances",
                c => new
                    {
                        LiveLessonAttendanceID = c.Int(nullable: false, identity: true),
                        LiveLessonSessionID = c.Int(nullable: false),
                        UserID = c.Int(nullable: false),
                        JoinedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.LiveLessonAttendanceID)
                .ForeignKey("dbo.LiveLessonSessions", t => t.LiveLessonSessionID, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.UserID, cascadeDelete: true)
                .Index(t => t.LiveLessonSessionID)
                .Index(t => t.UserID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.LiveLessonAttendances", "UserID", "dbo.Users");
            DropForeignKey("dbo.LiveLessonAttendances", "LiveLessonSessionID", "dbo.LiveLessonSessions");
            DropIndex("dbo.LiveLessonAttendances", new[] { "UserID" });
            DropIndex("dbo.LiveLessonAttendances", new[] { "LiveLessonSessionID" });
            DropTable("dbo.LiveLessonAttendances");
        }
    }
}
