using CenterPsyhologiAndDevelopment.Data.Entities;

namespace CenterPsyhologiAndDevelopment.Data.DAO
{
    public interface ICoursesDAO
    {
        IList<Courses> GetAllCourses();
        void AddCourse(int Id, string view, string type, string form, string kategory);
    }
}
