using System.ComponentModel.DataAnnotations;

namespace ScheduleDoctor.Domain
{
    public class Patient
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string EmailAddress { get; set; }

        public virtual ICollection<AppointmentPatient> AppointmentPatients { get; set; } = new List<AppointmentPatient>();
    }
}
