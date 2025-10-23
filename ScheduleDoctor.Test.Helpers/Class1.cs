
using Microsoft.EntityFrameworkCore;
using ScheduleDoctor.Persistence.EF;

namespace ScheduleDoctor.Test.Helpers
{
    public class TestHelper
    {
        public static ScheduleDoctorDbContext GetInMemoryDbContext(string InMemoryDatabaseName)
        {
            DbContextOptionsBuilder<ScheduleDoctorDbContext> optionsBuilder = new DbContextOptionsBuilder<ScheduleDoctorDbContext>();
            optionsBuilder.UseInMemoryDatabase(InMemoryDatabaseName);

            return new ScheduleDoctorDbContext(optionsBuilder.Options);
        }
    }
}
