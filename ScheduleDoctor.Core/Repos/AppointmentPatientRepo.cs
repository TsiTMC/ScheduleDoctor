using ScheduleDoctor.Core.Repos.Abstractions;
using ScheduleDoctor.Domain;
using ScheduleDoctor.Persistence.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScheduleDoctor.Core.Repos
{
    public class AppointmentPatientRepo : RepoBase<AppointmentPatient>
    {
        public AppointmentPatientRepo(ScheduleDoctorDbContext dbContext) : base(dbContext)
        {
        }
    }
}
