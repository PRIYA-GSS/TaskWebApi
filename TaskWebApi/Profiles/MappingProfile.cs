using AutoMapper;
using TaskWebApi.DTOs;
using TaskWebApi.Models;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        //User
        CreateMap<User, UserDto>();
        CreateMap<CreateUserDto, User>();
        //Task
        CreateMap<TaskItem, TaskDto>()
        .ForMember(dest => dest.AssignedUserName, opt => opt.MapFrom(src => src.User.Name));
        CreateMap<CreateTaskDto, TaskItem>();
        //Comment
        CreateMap<Comment, CommentDto>()
            .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.User.Name));
        CreateMap<CreateCommentDto, Comment>();
    }
}