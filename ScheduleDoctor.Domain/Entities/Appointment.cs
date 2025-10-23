using System.ComponentModel.DataAnnotations;

namespace ScheduleDoctor.Domain
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Required]
        public int DoctorId { get; set; }


        public Doctor Doctor { get; set; }
        public virtual ICollection<AppointmentPatient> AppointmentPatients { get; set; } = new List<AppointmentPatient>();
    }
}
