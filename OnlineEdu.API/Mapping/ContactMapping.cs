using AutoMapper;
using OnlineEdu.DTO.DTOs.ContactDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Mapping;

public class ContactMapping:Profile
{
    public ContactMapping()
    {
        CreateMap<UpdateContactDto, Contact>().ReverseMap();
        CreateMap<CreateContactDto, Contact>().ReverseMap();
    }
}
