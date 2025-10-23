using ScheduleDoctor.Core.Repos.Abstractions;
using ScheduleDoctor.Persistence.EF;

namespace ScheduleDoctor.Core.Repos
{
    public class RepoBase<T> : IRepo<T> where T : class
    {
        protected readonly ScheduleDoctorDbContext DbContext;

        public RepoBase(ScheduleDoctorDbContext dbContext)
        {
            DbContext = dbContext;
        }

        public Task AddAsync(T entity)
        {
            DbContext.Set<T>().Add(entity);
            return DbContext.SaveChangesAsync();
        }

        public Task DeleteAsync(int id)
        {
            DbContext.Set<T>().Remove(DbContext.Set<T>().Find(id));
            return DbContext.SaveChangesAsync();
        }

        public Task<IEnumerable<T>> GetAllAsync()
        {
            return (Task<IEnumerable<T>>)DbContext.Set<T>().AsEnumerable<T>();
        }

        public ValueTask<T?> GetByIdAsync(int id)
        {
            return DbContext.Set<T>().FindAsync(id);
        }

        public Task UpdateAsync(T entity)
        {
            DbContext.Set<T>().Update(entity);
            return DbContext.SaveChangesAsync();
        }
    }
}
