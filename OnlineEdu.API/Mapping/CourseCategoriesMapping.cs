using AutoMapper;
using OnlineEdu.DTO.DTOs.CourseCategoryDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Mapping;

public class CourseCategoriesMapping:Profile
{
    public CourseCategoriesMapping()
    {
        CreateMap<UpdateCourseCategoryDto, CourseCategory>().ReverseMap();
        CreateMap<ResultCourseCategoryDto, CourseCategory>().ReverseMap();
        CreateMap<CreateCourseCategoryDto, CourseCategory>().ReverseMap();
    }
}
