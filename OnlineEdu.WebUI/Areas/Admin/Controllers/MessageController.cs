using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.MessaageDTOs;
using OnlineEdu.WebUI.Validators.MessageValidators;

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
            var validate = new CreateMessageValidator();
            var validateResult = await validate.ValidateAsync(createMessageDto);
            if (!validateResult.IsValid)
            {
                foreach (var error in validateResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(createMessageDto);
            }
            var result = await _httpClient.PostAsJsonAsync("messages", createMessageDto);
            if(!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Mesaj oluşturulurken bir hata oluştu.");
                return View(createMessageDto);
            }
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
            var validate = new UpdateMessageValidator();
            var validateResult = await validate.ValidateAsync(updateMessageDto);
            if (!validateResult.IsValid)
            {
                foreach (var error in validateResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(updateMessageDto);
            }

            var result = await _httpClient.PutAsJsonAsync("messages", updateMessageDto);
            if (!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Mesaj güncellenirken bir hata oluştu.");
                return View(updateMessageDto);
            }
            return RedirectToAction("Index");
        }
    }
}
