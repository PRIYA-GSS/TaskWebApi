using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskWebApi.Interfaces;
using TaskWebApi.DTOs;
using TaskWebApi.Models;
namespace TaskWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : Controller
    {
        private readonly ICommentRepository _commentRepo;
        private readonly IMapper _mapper;
        public CommentsController(IMapper mapper, ICommentRepository commentRepo)
        {
            _commentRepo = commentRepo;
            _mapper = mapper;

        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetAllComments(int TaskId)
        {
            
            var comments = await _commentRepo.GetByTaskIdAsync(TaskId);
            return Ok(_mapper.Map<CommentDto>(comments));


        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CommentDto>> GetComment(int id)
        {
            var comment = await _commentRepo.GetByIdAsync(id);
            return Ok(_mapper.Map<CommentDto>(comment));
        }
        [HttpPost]
        public async Task<ActionResult<CommentDto>> CreateComment(CreateCommentDto dto)
        {
            var comment = _mapper.Map<Comment>(dto);
            await _commentRepo.AddAsync(comment);
            var savedComment = await _commentRepo.GetByIdAsync(comment.Id);
            var commentdto = _mapper.Map<CommentDto>(savedComment);
            return CreatedAtAction(nameof(GetComment), new { id = comment.Id } , commentdto);

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteComment(int id)
        {
            var comment = await _commentRepo.GetByIdAsync(id);
       
            if (comment == null) return NotFound();
            await  _commentRepo.DeleteAsync(comment);
            return NoContent();
        }
    }
}
