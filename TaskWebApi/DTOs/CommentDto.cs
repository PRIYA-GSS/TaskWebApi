using System.ComponentModel.DataAnnotations;

namespace TaskWebApi.DTOs
{
    public class CommentDto
    {

        public int Id { get; set; }
        public string Text { get; set; }
        public int TaskId { get; set; }
        public string CreatedByName { get; set; }

    }

    public class CreateCommentDto
    {

        [Required(ErrorMessage = "Text is required")]
        [StringLength(300, ErrorMessage = "Comment cannot exceed 300 characters")]

        public string Text { get; set; }
        [Required(ErrorMessage = "TaskId is required")]
        public int TaskId { get; set; }
        [Required(ErrorMessage = "CreatedBy is required")]
        public int CreatedBy { get; set; }
    }

}
