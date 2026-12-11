using AutoMapper;
using OnlineEdu.DTO.DTOs.BlogCategoryDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Mapping;

public class BlogCategoriesMapping:Profile
{
    public BlogCategoriesMapping()
    {
        CreateMap<UpdateBlogCategoryDto, BlogCategory>().ReverseMap();
        CreateMap<ResultBlogCategoryDto, BlogCategory>().ReverseMap();
        CreateMap<CreateBlogCategoryDto, BlogCategory>().ReverseMap();
    }
}
