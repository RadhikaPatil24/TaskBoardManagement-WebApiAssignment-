using AutoMapper;
using TaskBoardManagement.Models.Domain;
using TaskBoardManagement.Models.DTOs;

namespace TaskBoardManagement.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Domain → DTO
            CreateMap<Project, ProjectDto>().ReverseMap();

            // DTO → Domain
            CreateMap<CreateProjectDto, Project>().ReverseMap();
            CreateMap<UpdateProjectDto, Project>().ReverseMap();

            CreateMap<ProjectMember, ProjectMemberDto>().ReverseMap();
            CreateMap<CreateProjectMemberDto, ProjectMember>().ReverseMap();
            CreateMap<UpdateProjectMemberDto, ProjectMember>().ReverseMap();


            CreateMap<Tag, TagDto>().ReverseMap();
            CreateMap<CreateTagDto, Tag>().ReverseMap();
            CreateMap<UpdateTagDto, Tag>().ReverseMap();

            CreateMap<TaskItem, TaskItemDto>().ReverseMap();
            CreateMap<CreateTaskItemDto, TaskItem>().ReverseMap();
            CreateMap<UpdateTaskItemDto, TaskItem>().ReverseMap();

            CreateMap<TaskAssignment, TaskAssignmentDto>()
    .ForMember(dest => dest.TaskItemTitle,
               opt => opt.MapFrom(src => src.TaskItem.Title))
    .ForMember(dest => dest.AssignedToUserEmail,
               opt => opt.MapFrom(src => src.AssignedToUser.Email))
    .ForMember(dest => dest.AssignedByUserEmail,
               opt => opt.MapFrom(src => src.AssignedByUser.Email));

            CreateMap<CreateTaskAssignmentDto, TaskAssignment>();


            // Map domain -> DTO
            CreateMap<TaskTag, TaskTagDto>()
                .ForMember(dest => dest.TaskTitle, opt => opt.MapFrom(src => src.TaskItem.Title))
                .ForMember(dest => dest.TagName, opt => opt.MapFrom(src => src.Tag.Name));

            // Map DTO -> domain
            CreateMap<CreateTaskTagDto, TaskTag>();
            CreateMap<UpdateTaskTagDto, TaskTag>();
        }
    }
}
