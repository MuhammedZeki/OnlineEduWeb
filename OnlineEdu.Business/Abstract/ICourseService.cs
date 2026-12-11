using OnlineEdu.Entity.Entities;

namespace OnlineEdu.Business.Abstract;

public interface ICourseService : IGenericService<Course>
{
    List<Course> TGetCoursesWithCategory();
}
