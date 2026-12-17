using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.BannerDTOs;
using OnlineEdu.WebUI.Validators.BannerValidators;

namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BannerController : Controller
    {
        private readonly HttpClient _httpClient;

        public BannerController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OnlineEduApi");
        }

        public async Task<IActionResult> Index()
        {
            List<ResultBannerDto>? response = await _httpClient.GetFromJsonAsync<List<ResultBannerDto>>("banners");
            return View(response);
        }
        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"banners/{id}");
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateBannerDto createBannerDto)
        {
            var validate = new CreateBannerValidator();
            var validationResult =await validate.ValidateAsync(createBannerDto);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(createBannerDto);
            }
            var result = await _httpClient.PostAsJsonAsync("banners", createBannerDto);
            if (!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Banner oluşturulamadı.");
                return View(createBannerDto);
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update(int id)
        {
            UpdateBannerDto? response =await _httpClient.GetFromJsonAsync<UpdateBannerDto>($"banners/{id}");
            return View(response);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateBannerDto updateBannerDto)
        {
            var validate = new UpdateBannerValidator();
            var validationResult = await validate.ValidateAsync(updateBannerDto);
            if (!validationResult.IsValid)
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                    return View(updateBannerDto);
                }

            var result = await _httpClient.PutAsJsonAsync("banners", updateBannerDto);
            if (!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Banner güncellenemedi.");
                return View(updateBannerDto);
            }
            return RedirectToAction("Index");
        }
    }
}
