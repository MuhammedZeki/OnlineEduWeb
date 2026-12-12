using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.AboutDTOs;

namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AboutController : Controller
    {
        private readonly HttpClient _httpClient;

        public AboutController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OnlineEduApi");
        }
        public async Task<IActionResult> Index()
        {
            List<ResultAboutDto>? response = await _httpClient.GetFromJsonAsync<List<ResultAboutDto>>("abouts");
            return View(response);
        }
    }
}
