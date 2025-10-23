using Microsoft.EntityFrameworkCore;
using ScheduleDoctor.Domain;

namespace ScheduleDoctor.Persistence.EF
{
    public class ScheduleDoctorDbContext : DbContext
    {
        public ScheduleDoctorDbContext(DbContextOptions<ScheduleDoctorDbContext> options) : base(options)
        {
        }

        public virtual DbSet<Appointment> Appointments { get; set; }
        public virtual DbSet<AppointmentPatient> AppointmentPatients { get; set; }
        public virtual DbSet<Doctor> Doctors { get; set; }
        public virtual DbSet<Patient> Patients { get; set; }
        public virtual DbSet<Status> Statuses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppointmentPatient>()
                .HasKey(ap => new { ap.PatientId, ap.AppointmentId });

            // Seed data lookup data
            modelBuilder.Entity<Status>().HasData(
                new Status { Id = 1, Caption = "Scheduled" },
                new Status { Id = 2, Caption = "Checked-in" },
                new Status { Id = 3, Caption = "Completed" },
                new Status { Id = 4, Caption = "Canceled" },
                new Status { Id = 5, Caption = "No Show" }
            );
        }
    }
}
