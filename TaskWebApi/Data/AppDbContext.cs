using Microsoft.EntityFrameworkCore;
using TaskWebApi.Models;

namespace TaskWebApi.Data
{
    public class AppDbContext:DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }
        
       public DbSet<TaskItem> TaskItems { get; set; }
      public  DbSet<User> Users { get; set; }
       public DbSet<Comment> Comments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItem>()
               .HasOne(t => t.User)
               .WithMany(u => u.Tasks)
               .HasForeignKey(t => t.AssignedTo)
               .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Comment>()
               .HasOne(c => c.Task)
               .WithMany(t=>t.Comments)
               .HasForeignKey(c => c.TaskId)
               .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<User>()
               .HasMany(u => u.Comments)
               .WithOne(c => c.User)
               .HasForeignKey(c => c.CreatedBy)
               .OnDelete(DeleteBehavior.Restrict);

        }

        
    }
}
