using Microsoft.EntityFrameworkCore;
using TaskWebApi.Data;
using TaskWebApi.Interfaces;
using TaskWebApi.Models;
namespace TaskWebApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync() =>
            await _context.Users.ToListAsync();
        public async Task<User?> GetByIdAsync(int id)=>
            await _context.Users.FindAsync(id);

        public async Task AddAsync(User user)
        {
            string name = "priya";
            var email = "priya.gmail.com";
            User newuser = new User { Name = name };
           
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }


    }
}
