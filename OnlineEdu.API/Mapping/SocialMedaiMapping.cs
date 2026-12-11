using AutoMapper;
using OnlineEdu.DTO.DTOs.SocialMediaDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Mapping;

public class SocialMedaiMapping:Profile
{
    public SocialMedaiMapping()
    {
        CreateMap<UpdateSocialMediaDto, SocialMedia>().ReverseMap();
        CreateMap<CreateSocialMediaDto, SocialMedia>().ReverseMap();
    }
}
