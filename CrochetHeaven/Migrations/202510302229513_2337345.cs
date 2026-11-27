namespace CrochetHeaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _2337345 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Users", "HasPaid", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Users", "HasPaid");
        }
    }
}
