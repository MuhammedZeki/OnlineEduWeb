using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.Business.Abstract;
using OnlineEdu.DTO.DTOs.BlogDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsController(IBlogService _blogService,IMapper _mapper ): ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var values = _blogService.TGetBlogsWithCategory();
            var blogs = _mapper.Map<List<ResultBlogDto>>(values);
            return Ok(blogs);
        }


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_blogService.TGetById(id));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _blogService.TDelete(id);
            return Ok("Blog bilgileri silindi");
        }

        [HttpPost]
        public IActionResult Create(CreateBlogDto createBlogDto)
        {
            var Blog = _mapper.Map<Blog>(createBlogDto);
            _blogService.TCreate(Blog);
            return Ok("Blog bilgileri eklendi");
        }

        [HttpPut]
        public IActionResult Update(UpdateBlogDto updateBlogDto)
        {
            var Blog = _mapper.Map<Blog>(updateBlogDto);
            _blogService.TUpdate(Blog);
            return Ok("Blog bilgileri güncellendi");
        }
    }
}
