using System.ComponentModel.DataAnnotations;

namespace ScheduleDoctor.Domain
{
    public class AppointmentPatient
    {
        public int PatientId { get; set; }
        public int AppointmentId { get; set; }
        public int StatusId { get; set; }

        public Patient Patient { get; set; }
        public Appointment Appointment { get; set; }
        public Status Status { get; set; }
    }
}
