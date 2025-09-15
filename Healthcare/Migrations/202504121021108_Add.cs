namespace Healthcare.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add : DbMigration
    {
        public override void Up()
        {
            //CreateTable(
            //    "dbo.Logins",
            //    c => new
            //        {
            //            Id = c.Int(nullable: false, identity: true),
            //            Email = c.String(nullable: false),
            //            Password = c.String(nullable: false),
            //            RememberMe = c.Boolean(nullable: false),
            //        })
            //    .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Logins");
        }
    }
}
