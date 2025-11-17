using System.ComponentModel.DataAnnotations;

namespace TaskWebApi.Models
    
{
    class User
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;

        void SetEmail(string email)
        {
            this.Email = email;
        }
        string roll { get; set; }
        // Navigation
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
    public class Address
    {
        public void SetAddress(User user)
        {
            user.SetEmail(" ");
            string r = user.roll;
        }
    }
}
