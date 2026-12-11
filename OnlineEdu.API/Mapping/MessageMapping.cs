using AutoMapper;
using OnlineEdu.DTO.DTOs.MessaageDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Mapping;

public class MessageMapping:Profile
{
    public MessageMapping()
    {
        CreateMap<UpdateMessageDto, Message>().ReverseMap();
        CreateMap<CreateMessageDto, Message>().ReverseMap();
    }
}
