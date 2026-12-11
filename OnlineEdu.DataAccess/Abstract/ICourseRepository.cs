using OnlineEdu.Entity.Entities;

namespace OnlineEdu.DataAccess.Abstract;

public interface ICourseRepository :IRepository<Course>
{
    List<Course> GetCoursesWithCategory();
}
