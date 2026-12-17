using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.SubscriberDTOs;
using OnlineEdu.WebUI.Validators.SubscriberValidators;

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
            var validate = new CreateSubscriberValidator();
            var validateResult = await validate.ValidateAsync(createSubscriberDto);
            if (!validateResult.IsValid)
            {
                foreach (var error in validateResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(createSubscriberDto);
            }
            var result = await _httpClient.PostAsJsonAsync("subscribers", createSubscriberDto);
            if (!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the subscriber.");
                return View(createSubscriberDto);
            }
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
            var validate = new UpdateSubscriberValidator();
            var validateResult = await validate.ValidateAsync(updateSubscriberDto);
            if (!validateResult.IsValid) {
                foreach (var error in validateResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(updateSubscriberDto);
            }
            var result = await _httpClient.PutAsJsonAsync("subscribers", updateSubscriberDto);
            if (!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the subscriber.");
                return View(updateSubscriberDto);
            }
            return RedirectToAction("Index");
        }
    }
}
