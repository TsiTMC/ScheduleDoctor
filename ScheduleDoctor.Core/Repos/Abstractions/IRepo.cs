namespace ScheduleDoctor.Core.Repos.Abstractions
{
    // Using a repo pattern as the solution is not a large one at this point.
    // For a more complex solution, CQRS pattern would may be better suited.
    public interface IRepo<T>
    {
        ValueTask<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}
