using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskWebApi.Data;
using TaskWebApi.Interfaces;
using TaskWebApi.DTOs;
using TaskWebApi.Models;
namespace TaskWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : Controller
    {
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;

        public UsersController(IUserRepository userRepo, IMapper mapper)
        {
            _userRepo = userRepo;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers()
        {
            var users = await _userRepo.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<UserDto>>(users));
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            return Ok(_mapper.Map<UserDto>(user));
        }
        [HttpPost]
        public async Task<ActionResult<UserDto>> CreateUserAsync(CreateUserDto dto)
        {
            var user = _mapper.Map<User>(dto);
           await _userRepo.AddAsync(user);
            var userDto = _mapper.Map <UserDto>(user);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, userDto);
           

        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateUser(int id, CreateUserDto dto)
        {
            var user= await _userRepo.GetByIdAsync(id);
            if (user == null)
                return NotFound();
            _mapper.Map(dto, user);
            await _userRepo.UpdateAsync(user);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
           await _userRepo.DeleteAsync(user);
            return NoContent();

        }
    }
}
