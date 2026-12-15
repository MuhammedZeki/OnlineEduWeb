using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.CourseCategoryDTOs;
using OnlineEdu.WebUI.Validators.CourseCategoryValidators;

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
            var validate = new CreateCourseCategoryValidator();
            var validateResult = await validate.ValidateAsync(createCourseCategoryDto);
            if (!validateResult.IsValid)
            {
                foreach (var error in validateResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(createCourseCategoryDto);
            }
            var res = await _httpClient.PostAsJsonAsync("coursecategories", createCourseCategoryDto);
            if(!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Kategori oluşturulamadı.");
                return View(createCourseCategoryDto);
            }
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
            var validate = new UpdateCourseCategoryValidator();
            var validateResult = await validate.ValidateAsync(updateCourseCategoryDto);
            if (!validateResult.IsValid)
            {
                foreach (var error in validateResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(updateCourseCategoryDto);
            }
            var res = await _httpClient.PutAsJsonAsync("coursecategories", updateCourseCategoryDto);
            if (!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Kategori güncellenemedi.");
                return View(updateCourseCategoryDto);
            }
            return RedirectToAction("Index");
        }
    }
}
