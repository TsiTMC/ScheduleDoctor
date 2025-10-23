using Microsoft.Extensions.DependencyInjection;
using ScheduleDoctor.Core.Repos;
using ScheduleDoctor.Core.Repos.Abstractions;
using ScheduleDoctor.Domain;

namespace ScheduleDoctor.Core.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddRepos(this IServiceCollection services)
        {
            services.AddTransient<IRepo<Status>, StatusRepo>();
            services.AddTransient<IRepo<Doctor>, DoctorRepo>();
            services.AddTransient<IRepo<Patient>, PatientRepo>();
            services.AddTransient<IRepo<Appointment>, AppointmentRepo>();
            services.AddTransient<IRepo<AppointmentPatient>, AppointmentPatientRepo>();
        }
    }
}
