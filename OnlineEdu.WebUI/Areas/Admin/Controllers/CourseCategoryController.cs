using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.CourseCategoryDTOs;

namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourseCategoryController : Controller
    {
        private readonly HttpClient _httpClient;
        public CourseCategoryController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OnlineEduApi");
        }
        public async Task<IActionResult> Index()
        {
            List<ResultCourseCategoryDto>? res = await _httpClient.GetFromJsonAsync<List<ResultCourseCategoryDto>>("coursecategories");
            return View(res);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"coursecategories/{id}");
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCourseCategoryDto createCourseCategoryDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createCourseCategoryDto);
            }
            await _httpClient.PostAsJsonAsync("coursecategories", createCourseCategoryDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            UpdateCourseCategoryDto? res = await _httpClient.GetFromJsonAsync<UpdateCourseCategoryDto>($"coursecategories/{id}");
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateCourseCategoryDto updateCourseCategoryDto)
        {
            await _httpClient.PutAsJsonAsync("coursecategories", updateCourseCategoryDto);
            return RedirectToAction("Index");
        }
    }
}
