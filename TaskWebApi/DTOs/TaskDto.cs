using System.ComponentModel.DataAnnotations;

namespace TaskWebApi.DTOs
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
        public int AssignedTo { get; set; }
        public string AssignedUserName { get; set; }
        
        
    }
    public class CreateTaskDto
    {

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]

        public string Title { get; set; }
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }
        [Required(ErrorMessage = "DueDate is required")]
        public DateTime DueDate { get; set; }
       [ Required(ErrorMessage = "Status is required")]
         [RegularExpression("Pending|Completed", ErrorMessage = "Status must be either 'Pending' or 'Completed'")]
        public string Status { get; set; }
        [Required(ErrorMessage = "AssignedTo is required")]
        public int AssignedTo { get; set; }
    }
}
