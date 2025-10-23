using ScheduleDoctor.Core.Repos.Abstractions;
using ScheduleDoctor.Domain;
using ScheduleDoctor.Persistence.EF;

namespace ScheduleDoctor.Core.Repos
{
    public class PatientRepo : RepoBase<Patient>
    {
        public PatientRepo(ScheduleDoctorDbContext dbContext) : base(dbContext)
        {
        }
    }
}
