using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.CourseCategoryDTOs;

namespace OnlineEdu.WebUI.ViewComponents.Home
{
    public class _HomeCourseCategoryComponent(IHttpClientFactory httpClientFactory) : ViewComponent
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("OnlineEduApi");
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<ResultCourseCategoryDto>? res =await _httpClient.GetFromJsonAsync<List<ResultCourseCategoryDto>>("coursecategories/GetActiveCourseCategories");
            return View(res);
        }
    
    }
}
