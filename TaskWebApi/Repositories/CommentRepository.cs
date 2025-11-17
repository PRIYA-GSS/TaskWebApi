using Microsoft.EntityFrameworkCore;
using TaskWebApi.Data;
using TaskWebApi.Interfaces;
using TaskWebApi.Models;
namespace TaskWebApi.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly AppDbContext _context;
        public CommentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId) =>
                await _context.Comments.Include(c => c.User)
                                       .Where(c => c.TaskId == taskId)
                                       .ToListAsync();

        public async Task<Comment?> GetByIdAsync(int id) =>
            await _context.Comments.Include(c => c.User)
                                   .FirstOrDefaultAsync(c => c.Id == id);

        public async Task AddAsync(Comment comment)
        {
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Comment comment)
        {
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
        }

    }
}
