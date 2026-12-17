using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.SocialMediaDTOs;
using OnlineEdu.WebUI.Validators.SocialMediaValidators;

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
        var validate = new CreateSocialMediaValidator();
        var validateResult = await validate.ValidateAsync(createSocialMediaDto);
        if (!validateResult.IsValid)
        {
            foreach (var error in validateResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return View(createSocialMediaDto);
        }
        var result = await _httpClient.PostAsJsonAsync("socialmedias", createSocialMediaDto);
        if(!result.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Sosyal medya girişi oluşturulurken bir hata oluştu.");
            return View(createSocialMediaDto);
        }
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
        var validate = new UpdateSocialMediaValidator();
        var validateResult = await validate.ValidateAsync(updateSocialMediaDto);
        if (!validateResult.IsValid)
        {
            foreach (var error in validateResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return View(updateSocialMediaDto);
        }
        var result = await _httpClient.PutAsJsonAsync("socialmedias", updateSocialMediaDto);
        if (!result.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Sosyal medya girişi güncellenirken bir hata oluştu.");
            return View(updateSocialMediaDto);
        }
        return RedirectToAction("Index");
    }
}
}