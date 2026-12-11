using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.Business.Abstract;
using OnlineEdu.DTO.DTOs.AboutDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AboutsController(IGenericService<About> _aboutService, IMapper _mapper) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_aboutService.TGetList());
    }


    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        return Ok(_aboutService.TGetById(id));
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) { 
        _aboutService.TDelete(id);
        return Ok("Hakkımızda bilgileri silindi");
    }

    [HttpPost]  
    public IActionResult Create(CreateAboutDto createAboutDto)
    {
        var about = _mapper.Map<About>(createAboutDto);
        _aboutService.TCreate(about);
        return Ok("Hakkımızda bilgileri eklendi");
    }

    [HttpPut]
    public IActionResult Update(UpdateAboutDto updateAboutDto)
    {
        var about = _mapper.Map<About>(updateAboutDto);
        _aboutService.TUpdate(about);
        return Ok("Hakkımızda bilgileri güncellendi");
    }
}


