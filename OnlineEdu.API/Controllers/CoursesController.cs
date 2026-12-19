using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.Business.Abstract;
using OnlineEdu.Entity.Entities;
using OnlineEdu.DTO.DTOs.CourseDTOs;

namespace OnlineEdu.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController(ICourseService _courseService,IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var values = _courseService.TGetCoursesWithCategory();
            var courses = _mapper.Map<List<ResultCourseDto>>(values);
            return Ok(courses);
        }


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_courseService.TGetById(id));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _courseService.TDelete(id);
            return Ok("Kurs bilgileri silindi");
        }

        [HttpPost]
        public IActionResult Create(CreateCourseDto createCourseDto)
        {
            var Course = _mapper.Map<Course>(createCourseDto);
            _courseService.TCreate(Course);
            return Ok("Kurs bilgileri eklendi");
        }

        [HttpPut]
        public IActionResult Update(UpdateCourseDto updateCourseDto)
        {
            var Course = _mapper.Map<Course>(updateCourseDto);
            _courseService.TUpdate(Course);
            return Ok("Kurs bilgileri güncellendi");
        }
        [HttpGet("GetActiveCourses")]
        public IActionResult GetActiveCourses()
        {
            var courses = _courseService.TGetByFilterList(x => x.IsShown == true);
            return Ok(courses);
        }
    }
}
