namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Lesson4 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Messages", "Receiver_UserID", "dbo.Users");
            DropForeignKey("dbo.Messages", "Sender_UserID", "dbo.Users");
            DropIndex("dbo.Messages", new[] { "Receiver_UserID" });
            DropIndex("dbo.Messages", new[] { "Sender_UserID" });
            AddColumn("dbo.Messages", "MessageContent", c => c.String(nullable: false, maxLength: 1000));
            AddColumn("dbo.Messages", "DateSent", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Messages", "SenderId", c => c.String(nullable: false));
            AlterColumn("dbo.Messages", "ReceiverId", c => c.String(nullable: false));
            DropColumn("dbo.Messages", "Content");
            DropColumn("dbo.Messages", "SentAt");
            DropColumn("dbo.Messages", "Receiver_UserID");
            DropColumn("dbo.Messages", "Sender_UserID");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Messages", "Sender_UserID", c => c.Int());
            AddColumn("dbo.Messages", "Receiver_UserID", c => c.Int());
            AddColumn("dbo.Messages", "SentAt", c => c.DateTime(nullable: false));
            AddColumn("dbo.Messages", "Content", c => c.String());
            AlterColumn("dbo.Messages", "ReceiverId", c => c.Int(nullable: false));
            AlterColumn("dbo.Messages", "SenderId", c => c.Int(nullable: false));
            DropColumn("dbo.Messages", "DateSent");
            DropColumn("dbo.Messages", "MessageContent");
            CreateIndex("dbo.Messages", "Sender_UserID");
            CreateIndex("dbo.Messages", "Receiver_UserID");
            AddForeignKey("dbo.Messages", "Sender_UserID", "dbo.Users", "UserID");
            AddForeignKey("dbo.Messages", "Receiver_UserID", "dbo.Users", "UserID");
        }
    }
}
