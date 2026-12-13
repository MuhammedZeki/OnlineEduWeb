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
            if (!ModelState.IsValid)
            {
                return View(createTestimonialDto);
            }
            await _httpClient.PostAsJsonAsync("testimonials", createTestimonialDto);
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
            await _httpClient.PutAsJsonAsync("testimonials", updateTestimonialDto);
            return RedirectToAction("Index");
        }
    }
}
