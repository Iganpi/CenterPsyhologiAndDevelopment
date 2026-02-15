using CenterPsyhologiAndDevelopment.Data.Entities;

namespace CenterPsyhologiAndDevelopment.Services
{
    public interface ICoursesService
    {
        IList<Courses> GetAllCourses();
        void AddCourse( int id, string view, string type, string form, string kategory);

    }
}
