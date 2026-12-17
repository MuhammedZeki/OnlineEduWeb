using OnlineEdu.WebUI.Validators.TestimonialValidators;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.TestimonialDTOs;


namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TestimonialController : Controller
    {
        private readonly HttpClient _httpClient;
        public TestimonialController(IHttpClientFactory httpClientFactory) => _httpClient = httpClientFactory.CreateClient("OnlineEduApi");

        public async Task<IActionResult> Index()
        {
            List<ResultTestimonialDto>? res = await _httpClient.GetFromJsonAsync<List<ResultTestimonialDto>>("testimonials");
            return View(res);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"testimonials/{id}");
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTestimonialDto createTestimonialDto)
        {
            var validate = new OnlineEdu.WebUI.Validators.TestimonialValidators.CreateTestimonialValidator();
            var validateResult = await validate.ValidateAsync(createTestimonialDto);
            if (!validateResult.IsValid)
            {
                foreach (var error in validateResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(createTestimonialDto);
            }
            var result = await _httpClient.PostAsJsonAsync("testimonials", createTestimonialDto);
            if(!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Bir hata oluştu. Lütfen tekrar deneyiniz.");
                return View(createTestimonialDto);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            UpdateTestimonialDto? res = await _httpClient.GetFromJsonAsync<UpdateTestimonialDto>($"testimonials/{id}");
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateTestimonialDto updateTestimonialDto)
        {
            var validate= new OnlineEdu.WebUI.Validators.TestimonialValidators.UpdateTestimonialValidator();
            var validateResult = await validate.ValidateAsync(updateTestimonialDto);
            if (!validateResult.IsValid){
                foreach (var error in validateResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(updateTestimonialDto);
            }
            var result = await _httpClient.PutAsJsonAsync("testimonials", updateTestimonialDto);
            if (!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Bir hata oluştu. Lütfen tekrar deneyiniz.");
                return View(updateTestimonialDto);
            }
            return RedirectToAction("Index");
        }
    }
}
