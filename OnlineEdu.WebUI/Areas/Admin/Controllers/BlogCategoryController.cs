using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.BlogCategoryDTOs;
using OnlineEdu.WebUI.Validators.BlogCategoryValidators;

namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BlogCategoryController : Controller
    {
        private readonly HttpClient _httpClient;
        public BlogCategoryController(IHttpClientFactory httpClientFactory) => _httpClient = httpClientFactory.CreateClient("OnlineEduApi");



        public async Task<IActionResult> Index()
        {
            List<ResultBlogCategoryDto>? result = await _httpClient.GetFromJsonAsync<List<ResultBlogCategoryDto>>("blogcategories");
            return View(result);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"blogcategories/{id}");
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBlogCategoryDto createBlogCategoryDto)
        {   
            var validator = new CreateBlogCategoryValidator();
            var validationResult = await validator.ValidateAsync(createBlogCategoryDto);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(createBlogCategoryDto);
            }
            var response = await _httpClient.PostAsJsonAsync("blogcategories", createBlogCategoryDto);
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Kategori oluşturulamadı.");
                return View(createBlogCategoryDto);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            UpdateBlogCategoryDto? res = await _httpClient.GetFromJsonAsync<UpdateBlogCategoryDto>($"blogcategories/{id}");
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateBlogCategoryDto updateBlogCategoryDto)
        {
            var validator = new UpdateBlogCategoryValidator();
            var validationResult = await validator.ValidateAsync(updateBlogCategoryDto);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(updateBlogCategoryDto);
            }

           var res = await _httpClient.PutAsJsonAsync("blogcategories", updateBlogCategoryDto);
            if(!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Kategori güncellenemedi.");
                return View(updateBlogCategoryDto);
            }
            return RedirectToAction("Index");
        }
    }
}
