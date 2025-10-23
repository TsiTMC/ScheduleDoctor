using ScheduleDoctor.Core.Repos.Abstractions;
using ScheduleDoctor.Domain;
using ScheduleDoctor.Persistence.EF;

namespace ScheduleDoctor.Core.Repos
{
    public class DoctorRepo : RepoBase<Doctor>
    {
        public DoctorRepo(ScheduleDoctorDbContext dbContext) : base(dbContext)
        {
        }
    }
}
