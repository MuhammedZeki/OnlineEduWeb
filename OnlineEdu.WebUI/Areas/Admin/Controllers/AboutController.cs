using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.AboutDTOs;
using OnlineEdu.WebUI.Validators.AboutValidators;

namespace OnlineEdu.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AboutController : Controller
    {
        private readonly HttpClient _httpClient;

        public AboutController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OnlineEduApi");
        }
        public async Task<IActionResult> Index()
        {
            List<ResultAboutDto>? response = await _httpClient.GetFromJsonAsync<List<ResultAboutDto>>("abouts");
            return View(response);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"abouts/{id}");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Create() {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAboutDto createAboutDto)
        {
            var validate = new CreateAboutValidator();
            var validatorResult = await validate.ValidateAsync(createAboutDto);
            if (!validatorResult.IsValid)
            {
                foreach (var error in validatorResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(createAboutDto);
            }
            var result = await _httpClient.PostAsJsonAsync("abouts", createAboutDto);
            if(!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Hakkinda bilgisi oluşturulurken bir hata oluştu.");
                return View(createAboutDto);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            UpdateAboutDto? response = await _httpClient.GetFromJsonAsync<UpdateAboutDto>($"abouts/{id}");
            return View(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateAboutDto updateAboutDto)
        {
            var validate = new UpdateAboutValidator();
            var validatorResult = await validate.ValidateAsync(updateAboutDto);
            if (!validatorResult.IsValid)
            {
                foreach (var error in validatorResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(updateAboutDto);
            }
            var result = await _httpClient.PutAsJsonAsync("abouts", updateAboutDto);
            if(!result.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Hakkinda bilgisi güncellenirken bir hata oluştu.");
                return View(updateAboutDto);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
