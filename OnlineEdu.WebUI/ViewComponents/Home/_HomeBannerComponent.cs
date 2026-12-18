using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.BannerDTOs;

namespace OnlineEdu.WebUI.ViewComponents.Home
{
    public class _HomeBannerComponent(IHttpClientFactory httpClientFactory) : ViewComponent
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("OnlineEduApi");
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<ResultBannerDto>? res = await _httpClient.GetFromJsonAsync<List<ResultBannerDto>>("banners");
            return View(res);
        }
    }
}
