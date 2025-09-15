namespace Healthcare.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDoctorsTable : DbMigration
    {
        public override void Up()
        {
            //CreateTable(
            //    "dbo.Doctors",
            //    c => new
            //        {
            //            DoctorId = c.Int(nullable: false, identity: true),
            //            FullName = c.String(nullable: false, maxLength: 100),
            //            Email = c.String(nullable: false),
            //            PhoneNumber = c.String(),
            //            Specialization = c.String(maxLength: 100),
            //            Qualifications = c.String(),
            //            YearsOfExperience = c.Int(nullable: false),
            //            PasswordHash = c.String(),
            //            Role = c.String(),
            //        })
            //    .PrimaryKey(t => t.DoctorId);
            
            //AddColumn("dbo.Patients", "Email", c => c.String(nullable: false));
            //AddColumn("dbo.Patients", "PasswordHash", c => c.String());
            //AddColumn("dbo.Patients", "Role", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Patients", "Role");
            DropColumn("dbo.Patients", "PasswordHash");
            DropColumn("dbo.Patients", "Email");
            DropTable("dbo.Doctors");
        }
    }
}
