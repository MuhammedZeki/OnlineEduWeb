using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.SocialMediaDTOs;

namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SocialMediaController : Controller
    {
    private readonly HttpClient _httpClient;
    public SocialMediaController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("OnlineEduApi");
    }
    public async Task<IActionResult> Index()
    {
        List<ResultSocialMediaDto>? res = await _httpClient.GetFromJsonAsync<List<ResultSocialMediaDto>>("socialmedias");
        return View(res);
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _httpClient.DeleteAsync($"socialmedias/{id}");
        return RedirectToAction("Index");
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSocialMediaDto createSocialMediaDto)
    {
        if (!ModelState.IsValid)
        {
            return View(createSocialMediaDto);
        }
        await _httpClient.PostAsJsonAsync("socialmedias", createSocialMediaDto);
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Update(int id)
    {
        UpdateSocialMediaDto? res = await _httpClient.GetFromJsonAsync<UpdateSocialMediaDto>($"socialmedias/{id}");
        return View(res);
    }

    [HttpPost]
    public async Task<IActionResult> Update(UpdateSocialMediaDto updateSocialMediaDto)
    {
        await _httpClient.PutAsJsonAsync("socialmedias", updateSocialMediaDto);
        return RedirectToAction("Index");
    }
}
}