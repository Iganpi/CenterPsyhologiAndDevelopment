using CenterPsyhologiAndDevelopment.Data.DAO;
using CenterPsyhologiAndDevelopment.Data.Entities;

namespace CenterPsyhologiAndDevelopment.Services.Implementations
{
    public class CoursesService : ICoursesService
       { 
        private readonly ICoursesDAO _courseDao;
        public CoursesService(ICoursesDAO courseDao)
        {
            _courseDao = courseDao;
        }

       
        public IList<Courses> GetAllCourses()
        {
            return _courseDao.GetAllCourses();
        }
        public void AddCourse(int id,string view, string type, string form, string kategory)
        {
            _courseDao.AddCourse(id, view, type, form, kategory);
        }
    }
}
