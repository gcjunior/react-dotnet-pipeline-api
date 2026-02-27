using AutoMapper;
using AuthenticationApi.Models.Entities;
using AuthenticationApi.DTOs.Projects;
using AuthenticationApi.DTOs.ProjectUsers;

namespace AuthenticationApi.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // 1️⃣ Map ProjectUser -> ProjectUserDto
            CreateMap<ProjectUser, ProjectUserDto>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.Permission, opt => opt.MapFrom(src => src.Permission.ToString()));

            // 2️⃣ Map Project -> ProjectReadDto
            CreateMap<Project, ProjectReadDto>()
                .ForMember(dest => dest.Users,
                           opt => opt.MapFrom(src => src.ProjectUsers)); // AutoMapper now knows how to map each ProjectUser

            CreateMap<ProjectCreateDto, Project>();
            CreateMap<ProjectUpdateDto, Project>();

            CreateMap<ProjectUserCreateDto, ProjectUser>();
            CreateMap<ProjectUserUpdateDto, ProjectUser>()
                .ForMember(dest => dest.Permission,
               opt => opt.MapFrom(src => (ProjectPermission)src.Permission));

        }
    }
}
