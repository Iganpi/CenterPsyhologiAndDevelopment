using CenterPsyhologiAndDevelopment.Data.Entities;
using CenterPsyhologiAndDevelopment.Services;
using Microsoft.AspNetCore.Mvc;

namespace CenterPsyhologiAndDevelopment.Controllers
{
    [Route("/")]
    public class CoursesController: Controller
    {

        private readonly ICoursesService _coursesService;
        public CoursesController (ICoursesService coursesService)
        {
            _coursesService = coursesService;
        }
        [HttpGet]
        public IActionResult List() 
        {
            IList<Courses> courses=_coursesService.GetAllCourses();
            return View(courses);
        }

        //public IActionResult Add()
        //{
        //    IList<Courses> courses = _coursesService.GetAllCourses();
        //    return View(courses);
        //}

        [HttpPost("add_course")]
        public IActionResult AddCourse([FromForm] int id = 0, [FromForm] string view=" ", [FromForm] string type = " ", [FromForm] string form = " ", [FromForm] string kategory = " ")
        {
            _coursesService.AddCourse(id, view, type, form, kategory);
            return RedirectToAction(nameof(List));
        }
           

        
    }
}

