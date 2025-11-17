using Microsoft.EntityFrameworkCore;
using TaskWebApi.Data;
using TaskWebApi.Interfaces;
using TaskWebApi.Models;
namespace TaskWebApi.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;
        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<TaskItem>> GetTasksAsync(string? status, string? sortBy, int pageNumber, int pageSize)
        {
            var query = _context.TaskItems.Include(t => t.User).AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(t => t.Status == status);

            query = sortBy switch
            {

                "title" => query.OrderBy(t => t.Title),
                "dueDate" => query.OrderBy(t => t.DueDate),
                "status" => query.OrderBy(t => t.Status),
                _ => query.OrderBy(t => t.Id)

            };
            return await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id) =>
                await _context.TaskItems.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);

        public async Task AddAsync(TaskItem task)
        {
            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TaskItem task)
        {
            _context.TaskItems.Update(task);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TaskItem task)
        {
            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();
        }


    }
}
