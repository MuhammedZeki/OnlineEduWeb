using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineEdu.WebUI.DTOs.BlogCategoryDTOs;
using OnlineEdu.WebUI.DTOs.BlogDTOs;
using OnlineEdu.WebUI.Validators.BlogValidators;

namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BlogController : Controller
    {
        private readonly HttpClient _httpClient;
        public BlogController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OnlineEduApi");
        }
        public async Task CategoryList()
        {
            List<ResultBlogCategoryDto>? res = await _httpClient.GetFromJsonAsync<List<ResultBlogCategoryDto>>("blogcategories");

            if (res == null)
            {
                res = new List<ResultBlogCategoryDto>();
            }
            List<SelectListItem> categoryList = res.Select(c => new SelectListItem
            {
                Value = c.BlogCategoryId.ToString(),
                Text = c.Name
            }).ToList();
            ViewBag.BlogCategories = categoryList;
        }
        public async Task<IActionResult> Index()
        {
            List<ResultBlogDto> res = await _httpClient.GetFromJsonAsync<List<ResultBlogDto>>("blogs");
            return View(res);
        }
        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"blogs/{id}");
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Create()
        {
            await CategoryList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateBlogDto createBlogDto)
        {
            await CategoryList();
            var validator = new CreateBlogValidator();
            var validatorResult = await validator.ValidateAsync(createBlogDto);
            if (!validatorResult.IsValid)
            {
                foreach (var error in validatorResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(createBlogDto);
            }
            var res =await _httpClient.PostAsJsonAsync("blogs", createBlogDto);
            if (!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Blog oluşturulamadı.");
                return View(createBlogDto);
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update(int id)
        {
            await CategoryList();
            UpdateBlogDto? res = await _httpClient.GetFromJsonAsync<UpdateBlogDto>($"blogs/{id}");
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateBlogDto updateBlogDto)
        {
            await CategoryList();
            var validator = new UpdateBlogValidator();
            var validatorResult = await validator.ValidateAsync(updateBlogDto);
            if (!validatorResult.IsValid)
            {
                foreach (var error in validatorResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(updateBlogDto);
            }
            var res = await _httpClient.PutAsJsonAsync("blogs", updateBlogDto);
            if (!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Blog güncellenemedi.");
                return View(updateBlogDto);
            }
            return RedirectToAction("Index");
        }
    }
}
