using ScheduleDoctor.Core.Repos.Abstractions;
using ScheduleDoctor.Domain;
using ScheduleDoctor.Persistence.EF;

namespace ScheduleDoctor.Core.Repos
{
    public class StatusRepo : RepoBase<Status>
    {
        public StatusRepo(ScheduleDoctorDbContext dbContext) : base(dbContext)
        {
        }
    }
}
