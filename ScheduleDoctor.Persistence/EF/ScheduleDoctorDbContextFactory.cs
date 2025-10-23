using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using ScheduleDoctor.Persistence.EF;

namespace Tsietsi.Com.Data.EF
{
    public class ScheduleDoctorDbContextFactory : IDesignTimeDbContextFactory<ScheduleDoctorDbContext>
    {
        public ScheduleDoctorDbContext CreateDbContext(string[] args)
        {
            // Get the configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            // Get the connection string
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // Create DbContext options
            var optionsBuilder = new DbContextOptionsBuilder<ScheduleDoctorDbContext>();
            optionsBuilder.UseNpgsql(connectionString);

            return new ScheduleDoctorDbContext(optionsBuilder.Options);
        }
    }
}
