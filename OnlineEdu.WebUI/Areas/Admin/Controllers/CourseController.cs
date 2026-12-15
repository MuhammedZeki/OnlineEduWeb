using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineEdu.WebUI.DTOs.BlogCategoryDTOs;
using OnlineEdu.WebUI.DTOs.BlogDTOs;
using OnlineEdu.WebUI.DTOs.CourseCategoryDTOs;
using OnlineEdu.WebUI.DTOs.CourseDTOs;
using OnlineEdu.WebUI.Validators.BlogValidators;
using OnlineEdu.WebUI.Validators.CourseValidators;

namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourseController : Controller
    {
        private readonly HttpClient _httpClient;
        public CourseController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OnlineEduApi");
        }
        public async Task CourseList()
        {
            List<ResultCourseCategoryDto>? res = await _httpClient.GetFromJsonAsync<List<ResultCourseCategoryDto>>("coursecategories");

            if (res == null)
            {
                res = new List<ResultCourseCategoryDto>();
            }
            List<SelectListItem> categoryList = res.Select(c => new SelectListItem
            {
                Value = c.CourseCategoryId.ToString(),
                Text = c.Name
            }).ToList();
            ViewBag.CourseCategories = categoryList;
        }
        public async Task<IActionResult> Index()
        {
            List<ResultCourseDto> res = await _httpClient.GetFromJsonAsync<List<ResultCourseDto>>("courses");
            return View(res);
        }
        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"courses/{id}");
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Create()
        {
            await CourseList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCourseDto createCourseDto)
        {
            await CourseList();
            var validator = new CreateCourseValidator();
            var validatorResult = await validator.ValidateAsync(createCourseDto);
            if (!validatorResult.IsValid)
            {
                foreach (var error in validatorResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(createCourseDto);
            }
            var res = await _httpClient.PostAsJsonAsync("courses", createCourseDto);
            if (!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Kurs oluşturulamadı.");
                return View(createCourseDto);
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update(int id)
        {
            await CourseList();
            UpdateCourseDto? res = await _httpClient.GetFromJsonAsync<UpdateCourseDto>($"courses/{id}");
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateCourseDto updateCourseDto)
        {
            await CourseList();
            var validator = new UpdateCourseValidator();
            var validatorResult = await validator.ValidateAsync(updateCourseDto);
            if (!validatorResult.IsValid)
            {
                foreach (var error in validatorResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(updateCourseDto);
            }
            var res = await _httpClient.PutAsJsonAsync("courses", updateCourseDto);
            if (!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Kurs güncellenemedi.");
                return View(updateCourseDto);
            }
            return RedirectToAction("Index");
        }
    }
}
