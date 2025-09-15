using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace Healthcare.Models
{
    public class HealthDBContext : DbContext
    {
        public HealthDBContext() : base("name=HealthDBContext") { }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Availability> Availabilities { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public System.Data.Entity.DbSet<Healthcare.Models.Login> Logins { get; set; }
    }
}