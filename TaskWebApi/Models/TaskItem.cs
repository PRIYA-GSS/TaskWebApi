namespace TaskWebApi.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "Pending";

        // Foreign Key
        public int AssignedTo { get; set; }
        public User User { get; set; }

        // Navigation
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
