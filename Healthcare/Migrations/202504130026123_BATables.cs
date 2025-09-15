namespace Healthcare.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BATables : DbMigration
    {
        public override void Up()
        {
            //CreateTable(
            //    "dbo.Appointments",
            //    c => new
            //        {
            //            Id = c.Int(nullable: false, identity: true),
            //            Name = c.String(nullable: false),
            //            Email = c.String(nullable: false),
            //            PhoneNumber = c.String(nullable: false),
            //            AppointmentDate = c.DateTime(nullable: false),
            //            AppointmentTime = c.Time(nullable: false, precision: 7),
            //            Notes = c.String(),
            //        })
            //    .PrimaryKey(t => t.Id);
            
            //CreateTable(
            //    "dbo.Availabilities",
            //    c => new
            //        {
            //            Id = c.Int(nullable: false, identity: true),
            //            Date = c.DateTime(nullable: false),
            //            StartTime = c.Time(nullable: false, precision: 7),
            //            EndTime = c.Time(nullable: false, precision: 7),
            //        })
            //    .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Availabilities");
            DropTable("dbo.Appointments");
        }
    }
}
