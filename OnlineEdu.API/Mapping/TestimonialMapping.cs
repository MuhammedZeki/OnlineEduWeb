using AutoMapper;
using OnlineEdu.DTO.DTOs.TestimonialDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Mapping;

public class TestimonialMapping:Profile
{
    public TestimonialMapping()
    {
        CreateMap<UpdateTestimonialDto, Testimonial>().ReverseMap();
        CreateMap<CreateTestimonialDto, Testimonial>().ReverseMap();
    }
}
