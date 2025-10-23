using Microsoft.EntityFrameworkCore;
using ScheduleDoctor.Core.Repos;
using ScheduleDoctor.Core.Repos.Abstractions;
using ScheduleDoctor.Domain;
using ScheduleDoctor.Test.Helpers;

namespace ScheduleDoctor.Core.Test
{
    public class RepoBaseTests
    {
        private readonly string defaultDoctorEmailAddress = "john.naidoo@doctorly.com";

        [Fact]
        public async Task AddAsync_AddOneEntry_ShouldBePersisted()
        {
            // Arrange
            var dbContext = TestHelper.GetInMemoryDbContext("TestAdding");
            var repo = new RepoBase<Doctor>(dbContext);

            // Act
            var doctor = new Doctor
            {
                FirstName = "John",
                LastName = "Naidoo",
                EmailAddress = defaultDoctorEmailAddress
            };

            await repo.AddAsync(doctor);

            // Assert
            var isDoctorPersisted = dbContext.Doctors.Any(d => d.EmailAddress == defaultDoctorEmailAddress);
            Assert.True(isDoctorPersisted);
        }

        [Fact]
        public async Task AddAsync_AddOneEntryButCheckAgainstANonExistentOne_ShouldBeFalse()
        {
            // Arrange
            var dbContext = TestHelper.GetInMemoryDbContext("TestAdding_Negative");
            var repo = new RepoBase<Doctor>(dbContext);

            // Act
            var doctor = new Doctor
            {
                FirstName = "John",
                LastName = "Naidoo",
                EmailAddress = defaultDoctorEmailAddress
            };

            await repo.AddAsync(doctor);

            // Assert
            var isDoctorPersisted = dbContext.Doctors.Any(d => d.EmailAddress == "jack.smith@doctorly.com");
            Assert.False(isDoctorPersisted);
        }

        [Fact]
        public async Task UpdateAsync_ChangeName_ShouldBeReflectChange()
        {
            // Arrange
            var dbContext = TestHelper.GetInMemoryDbContext("TestUpdate");
            var repo = new RepoBase<Doctor>(dbContext);
            var doctor = new Doctor
            {
                FirstName = "John",
                LastName = "Naidoo",
                EmailAddress = defaultDoctorEmailAddress
            };

            await repo.AddAsync(doctor);
            dbContext.ChangeTracker.Clear();
            // Act

            var doctorToUpdate = new Doctor
            {
                Id = 1, // Assuming the first added doctor gets Id 1. Would need to validate the behaviour of the InMemory database in parallel test runs
                FirstName = "John Harrold",
                LastName = "Naidoo",
                EmailAddress = defaultDoctorEmailAddress
            };

            await repo.UpdateAsync(doctorToUpdate);

            // Assert
            var updatedDoctor = dbContext.Doctors.AsNoTracking().First(d => d.EmailAddress == defaultDoctorEmailAddress);
            Assert.Equal(doctorToUpdate.FirstName, updatedDoctor.FirstName);
        }


        // Confirmed when this test was included that InMemory database wasn't resetting between tests in parallel
        // To resolve this, I provided database names for each test - will need check best practice on this
        [Fact]
        public async Task DeleteAsync_DeleteEntry_ShouldNoLongerExist()
        {
            // Arrange
            var dbContext = TestHelper.GetInMemoryDbContext("TestDelete");
            var repo = new RepoBase<Doctor>(dbContext);
            var doctor = new Doctor
            {
                FirstName = "John",
                LastName = "Naidoo",
                EmailAddress = defaultDoctorEmailAddress
            };

            await repo.AddAsync(doctor);
            dbContext.ChangeTracker.Clear();

            // Act
            await repo.DeleteAsync(1);

            // Assert
            var isDoctorPersisted = dbContext.Doctors.Any(d => d.EmailAddress == defaultDoctorEmailAddress);

            Assert.False(isDoctorPersisted);
        }


        [Fact]
        public async Task GetByIdAsync_ExistingEntry_ShouldReturnEntry()
        {
            // Arrange
            var dbContext = TestHelper.GetInMemoryDbContext("TestGetById");
            var repo = new RepoBase<Doctor>(dbContext);
            var doctor = new Doctor
            {
                FirstName = "John",
                LastName = "Naidoo",
                EmailAddress = defaultDoctorEmailAddress
            };

            await repo.AddAsync(doctor);
            dbContext.ChangeTracker.Clear();

            // Act
            var retrievedDoctor = await repo.GetByIdAsync(1);

            // Assert
            Assert.NotNull(retrievedDoctor);
            Assert.Equal(defaultDoctorEmailAddress, retrievedDoctor.EmailAddress);
        }
    }
}