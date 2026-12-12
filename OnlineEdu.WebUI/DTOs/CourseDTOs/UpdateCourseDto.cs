namespace OnlineEdu.WebUI.DTOs.CourseDTOs;

public class UpdateCourseDto
{
    public int CourseId { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public bool IsShown { get; set; }
    public decimal Price { get; set; }
    public int CourseCategoryId { get; set; }
}
