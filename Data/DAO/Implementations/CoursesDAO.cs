using CenterPsyhologiAndDevelopment.Data.Entities;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace CenterPsyhologiAndDevelopment.Data.DAO.Implementations
{
    public class CoursesDAO : ICoursesDAO
    {
        private const string CONNECTION_NAME = "Default";
        private readonly string _connectionString;
        public CoursesDAO(IConfiguration configuration)
        {
            string? connectionString = configuration.GetConnectionString(CONNECTION_NAME);//адрес подключения бд

            if(string.IsNullOrEmpty(connectionString)) 
                throw new MissingFieldException("Нет адреса строки подключения");

            _connectionString = connectionString;
        }

        

        public IList<Courses> GetAllCourses()
        {
            IList<Courses> courses = [];

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                SqlCommand command = connection.CreateCommand();

                command.CommandText= "SELECT [Id], [View], [Type], [Form], [Kategory] FROM [Course]";

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.HasRows) return courses;//если записей нет вернем пустой список


                    while (reader.Read())
                    {
                        Courses course = new Courses()
                        {
                            Id = reader.GetInt32(0),
                            View =  reader.GetString(1),
                            Type =  reader.GetString(2),
                            Form =  reader.GetString(3),
                            Kategory =  reader.GetString(4) 
                        };
                        courses.Add(course);
                    }
                }
            }
            
            return courses;
        }
        public void AddCourse(int id, string view, string type, string form, string kategory)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                SqlCommand command = connection.CreateCommand();

                
                command.CommandText = "INSERT INTO [Course] ([Id], [View], [Type], [Form], [Kategory] ) VALUES (@Id, @View, @Type, @Form, @Kategory)";
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@View", view);
                command.Parameters.AddWithValue("@Type", type);
                command.Parameters.AddWithValue("@Form", form);
                command.Parameters.AddWithValue("@Kategory", kategory);

                command.ExecuteNonQuery();
            }
        }
    }
}
