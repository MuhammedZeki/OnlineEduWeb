using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.BannerDTOs;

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
            if (!ModelState.IsValid)
            {
                return View(createBannerDto);
            }
            await _httpClient.PostAsJsonAsync("banners", createBannerDto);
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
            await _httpClient.PutAsJsonAsync("banners", updateBannerDto);
            return RedirectToAction("Index");
        }
    }
}
