namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Lesson3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Messages", "IsVoiceNote", c => c.Boolean(nullable: false));
            AddColumn("dbo.Messages", "AudioFilePath", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Messages", "AudioFilePath");
            DropColumn("dbo.Messages", "IsVoiceNote");
        }
    }
}
