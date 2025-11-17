using TaskWebApi.Models;

namespace TaskWebApi.Interfaces
{
    public interface ICommentRepository
    {

        Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId);
        Task<Comment?> GetByIdAsync(int id);
        Task AddAsync(Comment comment);
        Task DeleteAsync(Comment comment);

    }
}
