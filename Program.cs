using CenterPsyhologiAndDevelopment.Data.DAO;
using CenterPsyhologiAndDevelopment.Data.DAO.Implementations;
using CenterPsyhologiAndDevelopment.Services;
using CenterPsyhologiAndDevelopment.Services.Implementations;

namespace CenterPsyhologiAndDevelopment
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<ICoursesDAO, CoursesDAO>();
            builder.Services.AddScoped<ICoursesService, CoursesService>();
            var app = builder.Build();

            app.MapControllers();

            app.Run();
            
        }
    }
}
