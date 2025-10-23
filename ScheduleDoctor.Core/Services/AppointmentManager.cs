using ScheduleDoctor.Core.Dtos;
using ScheduleDoctor.Core.Repos.Abstractions;
using ScheduleDoctor.Domain;

namespace ScheduleDoctor.Core.Services
{
    /// <summary>
    /// The AppointmentManager is responsible operations for scheduling, updating, and canceling appointments.
    /// </summary>
    public class AppointmentManager
    {
        private IRepo<Appointment> _appointmentRepo;
        private IRepo<AppointmentPatient> _appointmentPatientRepo;
        private IRepo<Doctor> _doctorRepo;
        private IRepo<Patient> _patientRepo;


        public AppointmentManager(IRepo<Doctor> doctorRepo, IRepo<Patient> patientRepo, IRepo<Appointment> appointmentRepo)
        {
            _doctorRepo = doctorRepo;
            _patientRepo = patientRepo;
            _appointmentRepo = appointmentRepo;
        }

        public async Task<Appointment> ScheduleAppointmentAsync(AppointmentScheduleDto appointmentSchedule)
        {
            var appointment = new Appointment
            {
                DoctorId = appointmentSchedule.DoctorId,
                StartTime = appointmentSchedule.StartTime,
                EndTime = appointmentSchedule.StartTime.AddMinutes(appointmentSchedule.SlotInMinutes),
                Title = appointmentSchedule.Title,
                Description = appointmentSchedule.Description
            };

            await _appointmentRepo.AddAsync(appointment);

            var appointmentPatient = new AppointmentPatient
            {
                AppointmentId = appointment.Id,
                PatientId = appointmentSchedule.PatientId
            };

            await _appointmentPatientRepo.AddAsync(appointmentPatient);

            return appointment;
        }
    }
}