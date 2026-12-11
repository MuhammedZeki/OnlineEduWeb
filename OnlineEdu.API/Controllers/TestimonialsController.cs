using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.Business.Abstract;
using OnlineEdu.DTO.DTOs.SubscriberDTOs;
using OnlineEdu.DTO.DTOs.TestimonialDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestimonialsController(IGenericService<Testimonial> _testimonialService,IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(_testimonialService.TGetList());
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_testimonialService.TGetById(id));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _testimonialService.TDelete(id);
            return Ok("Testimonial bilgileri silindi");
        }

        [HttpPost]
        public IActionResult Create(CreateTestimonialDto createTestimonialDto)
        {
            var Testimonial = _mapper.Map<Testimonial>(createTestimonialDto);
            _testimonialService.TCreate(Testimonial);
            return Ok("Testimonial bilgileri eklendi");
        }

        [HttpPut]
        public IActionResult Update(UpdateTestimonialDto updateTestimonialDto)
        {
            var Testimonial = _mapper.Map<Testimonial>(updateTestimonialDto);
            _testimonialService.TUpdate(Testimonial);
            return Ok("Testimonial bilgileri güncellendi");
        }
    }
}
