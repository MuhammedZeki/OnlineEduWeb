using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WebUI.DTOs.CourseDTOs;

namespace OnlineEdu.WebUI.ViewComponents.Home
{
    public class _HomeCourseComponent(IHttpClientFactory httpClientFactory):ViewComponent
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("OnlineEduApi");
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<ResultCourseDto>? res = await _httpClient.GetFromJsonAsync<List<ResultCourseDto>>("courses/GetActiveCourses");
            return View(res);
        }
    }
}
