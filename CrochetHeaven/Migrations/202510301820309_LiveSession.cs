namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LiveSession : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.LiveLessonSessions",
                c => new
                    {
                        LiveLessonSessionID = c.Int(nullable: false, identity: true),
                        LessonID = c.Int(nullable: false),
                        InstructorID = c.Int(nullable: false),
                        Title = c.String(),
                        Description = c.String(),
                        ScheduledAt = c.DateTime(nullable: false),
                        IsLive = c.Boolean(nullable: false),
                        StreamUrl = c.String(),
                        EndedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.LiveLessonSessionID)
                .ForeignKey("dbo.Lessons", t => t.LessonID, cascadeDelete: true)
                .Index(t => t.LessonID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.LiveLessonSessions", "LessonID", "dbo.Lessons");
            DropIndex("dbo.LiveLessonSessions", new[] { "LessonID" });
            DropTable("dbo.LiveLessonSessions");
        }
    }
}
