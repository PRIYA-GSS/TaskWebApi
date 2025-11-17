namespace TaskWebApi.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;

        // Foreign Keys
        public int CreatedBy { get; set; }
        public User User { get; set; }

        public int TaskId { get; set; }
        public TaskItem Task { get; set; }
    }
}
