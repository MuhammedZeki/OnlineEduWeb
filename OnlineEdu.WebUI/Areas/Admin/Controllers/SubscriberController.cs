using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.SubscriberDTOs;

namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SubscriberController : Controller
    {
        private readonly HttpClient _httpClient;
        public SubscriberController(IHttpClientFactory httpClientFactory) => _httpClient = httpClientFactory.CreateClient("OnlineEduApi");

        public async Task<IActionResult> Index()
        {
            List<ResultSubscriberDto>? res = await _httpClient.GetFromJsonAsync<List<ResultSubscriberDto>>("subscribers");
            return View(res);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"subscribers/{id}");
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSubscriberDto createSubscriberDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createSubscriberDto);
            }
            await _httpClient.PostAsJsonAsync("subscribers", createSubscriberDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            UpdateSubscriberDto? res = await _httpClient.GetFromJsonAsync<UpdateSubscriberDto>($"subscribers/{id}");
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateSubscriberDto updateSubscriberDto)
        {
            await _httpClient.PutAsJsonAsync("subscribers", updateSubscriberDto);
            return RedirectToAction("Index");
        }
    }
}
