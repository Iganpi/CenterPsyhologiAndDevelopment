 using System.ComponentModel.DataAnnotations;
namespace CenterPsyhologiAndDevelopment.Data.Entities
{
   
    public class Courses
    {
        [Required(ErrorMessage = "Идентификатор обязателен")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(100, ErrorMessage = "Не более 100 символов")]
        public string View { get; set; }

        [StringLength(50, ErrorMessage = "Не более 50 символов")]
        public string Type { get; set; }

        [StringLength(50, ErrorMessage = "Не более 50 символов")]
        public string Form { get; set; }

        [StringLength(50, ErrorMessage = "Не более 50 символов")]
        [Display(Name = "Категория")]
        public string Kategory { get; set; }
    }

}
