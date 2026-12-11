using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.Business.Abstract;
using OnlineEdu.DTO.DTOs.BannerDTOs;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BannersController(IGenericService<Banner> _bannerService,IMapper _mapper) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_bannerService.TGetList());
    }


    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        return Ok(_bannerService.TGetById(id));
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _bannerService.TDelete(id);
        return Ok("Banner bilgileri silindi");
    }

    [HttpPost]
    public IActionResult Create(CreateBannerDto createBannerDto)
    {
        var Banner = _mapper.Map<Banner>(createBannerDto);
        _bannerService.TCreate(Banner);
        return Ok("Banner bilgileri eklendi");
    }

    [HttpPut]
    public IActionResult Update(UpdateBannerDto updateBannerDto)
    {
        var Banner = _mapper.Map<Banner>(updateBannerDto);
        _bannerService.TUpdate(Banner);
        return Ok("Banner bilgileri güncellendi");
    }


}
