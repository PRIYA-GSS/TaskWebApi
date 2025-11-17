using TaskWebApi.Models;

namespace TaskWebApi.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetTasksAsync(string? status, string? sortBy, int pageNumber, int pageSize);
        Task<TaskItem?> GetByIdAsync(int id);

        Task AddAsync(TaskItem task);
        Task UpdateAsync(TaskItem task);
        Task DeleteAsync(TaskItem task);

    }
}
