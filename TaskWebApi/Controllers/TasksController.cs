using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskWebApi.Data;
using TaskWebApi.DTOs;
using TaskWebApi.Interfaces;
using TaskWebApi.Models;
namespace TaskWebApi.Controllers
{
        [Route("api/[controller]")]
        [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _taskRepo;
        private readonly IMapper _mapper;

        public TasksController(ITaskRepository taskRepo, IMapper mapper)
        {
            _taskRepo = taskRepo;
            _mapper = mapper;

        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasks(string? status, string? sortBy, int pageNumber=1 , int pageSize=10)
        {
            var tasks = await _taskRepo.GetTasksAsync(status, sortBy, pageNumber, pageSize);
            return Ok(_mapper.Map<IEnumerable<TaskDto>>(tasks));
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetTask(int id)
        {
            var task = await _taskRepo.GetByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(_mapper.Map<TaskDto>(task));
        }
        [HttpPost]
        public async Task<ActionResult<TaskDto>> CreateTask(CreateTaskDto dto)
        {
            var task = _mapper.Map<TaskItem>(dto);
            await _taskRepo.AddAsync(task);
            var taskDto = _mapper.Map<TaskDto>(task);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, taskDto);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id,CreateTaskDto dto)
        {
            var task = await _taskRepo.GetByIdAsync(id);
            if (task == null) return NotFound();

            _mapper.Map(dto, task);//copies values from dto to task
            await _taskRepo.UpdateAsync(task);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task=await _taskRepo.GetByIdAsync(id);
            if (task == null) return NotFound();

            await _taskRepo.DeleteAsync(task);
            return NoContent();

        }
    }
}
