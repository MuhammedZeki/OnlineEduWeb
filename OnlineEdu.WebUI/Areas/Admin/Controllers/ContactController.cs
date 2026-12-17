using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.ContactDTOs;
using OnlineEdu.WebUI.Validators.ContactValidators;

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
            var validate = new CreateContactValidator();
            var validateResult = await validate.ValidateAsync(createContactDto);

            if (!validateResult.IsValid)
            {
                foreach (var error in validateResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(createContactDto);
            }
            var result = await _httpClient.PostAsJsonAsync("contacts", createContactDto);
            if(!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "İletişim bilgisi oluşturulurken bir hata oluştu.");
                return View(createContactDto);
            }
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
            var validate = new UpdateContactValidator();
            var validateResult = await validate.ValidateAsync(updateContactDto);
            if (!validateResult.IsValid) {
                foreach (var error in validateResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(updateContactDto);
            }

            var result = await _httpClient.PutAsJsonAsync("contacts", updateContactDto);
            if (!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "İletişim bilgisi güncellenirken bir hata oluştu.");
                return View(updateContactDto);
            }
            return RedirectToAction("Index");
        }
    }
}
