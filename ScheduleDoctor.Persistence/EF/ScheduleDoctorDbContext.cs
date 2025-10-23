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
        }
    }
}
