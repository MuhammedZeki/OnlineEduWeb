using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.MessaageDTOs;

namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MessageController : Controller
    {
        private readonly HttpClient _httpClient;
        public MessageController(IHttpClientFactory httpClientFactory)=> _httpClient = httpClientFactory.CreateClient("OnlineEduApi");


        public async Task<IActionResult> Index()
        {
            List<ResultMessageDto>? res = await _httpClient.GetFromJsonAsync<List<ResultMessageDto>>("messages");
            return View(res);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"messages/{id}");
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMessageDto createMessageDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createMessageDto);
            }
            await _httpClient.PostAsJsonAsync("messages", createMessageDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            UpdateMessageDto? res = await _httpClient.GetFromJsonAsync<UpdateMessageDto>($"messages/{id}");
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateMessageDto updateMessageDto)
        {
            await _httpClient.PutAsJsonAsync("messages", updateMessageDto);
            return RedirectToAction("Index");
        }
    }
}
