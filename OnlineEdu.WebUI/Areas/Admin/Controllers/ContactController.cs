using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.ContactDTOs;

namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ContactController : Controller
    {
        private readonly HttpClient _httpClient;
        public ContactController(IHttpClientFactory httpClientFactory) => _httpClient = httpClientFactory.CreateClient("OnlineEduApi");
        
        public async Task<IActionResult> Index()
        {
            List<ResultContactDto>? res = await _httpClient.GetFromJsonAsync<List<ResultContactDto>>("contacts");
            return View(res);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"contacts/{id}");
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateContactDto createContactDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createContactDto);
            }
            await _httpClient.PostAsJsonAsync("contacts", createContactDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            UpdateContactDto? res = await _httpClient.GetFromJsonAsync<UpdateContactDto>($"contacts/{id}");
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateContactDto updateContactDto)
        {
            await _httpClient.PutAsJsonAsync("contacts", updateContactDto);
            return RedirectToAction("Index");
        }
    }
}
