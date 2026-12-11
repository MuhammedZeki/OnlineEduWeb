using AutoMapper;
using OnlineEdu.DTO.DTOs.AboutDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Mapping;

public class AboutMapping:Profile
{
    public AboutMapping()
    {
        CreateMap<UpdateAboutDto, About>().ReverseMap();
        CreateMap<CreateAboutDto, About>().ReverseMap();
    }
}
