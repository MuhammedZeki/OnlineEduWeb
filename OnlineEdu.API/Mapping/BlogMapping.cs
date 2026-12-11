using AutoMapper;
using OnlineEdu.DTO.DTOs.BlogDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Mapping;

public class BlogMapping:Profile
{
    public BlogMapping()
    {
        CreateMap<UpdateBlogDto, Blog>().ReverseMap();
        CreateMap<ResultBlogDto, Blog>().ReverseMap();
        CreateMap<CreateBlogDto, Blog>().ReverseMap();
    }
}
