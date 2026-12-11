using AutoMapper;
using OnlineEdu.DTO.DTOs.CourseDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Mapping;

public class CourseMapping:Profile
{
    public CourseMapping()
    {
        CreateMap<UpdateCourseDto, Course>().ReverseMap();
        CreateMap<CreateCourseDto, Course>().ReverseMap();
        CreateMap<ResultCourseDto, Course>().ReverseMap();
    }
}
