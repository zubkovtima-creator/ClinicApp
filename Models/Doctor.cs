using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicApp.Models
{
    public class Doctor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "ПIБ обов'язкове")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "ПIБ має бути від 2 до 100 символів")]
        [Display(Name = "ПIБ лікаря")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Телефон обов'язковий")]
        [Phone(ErrorMessage = "Введіть коректний номер телефону")]
        [Display(Name = "Контактний телефон")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Спеціалізація обов'язкова")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Спеціалізація має бути від 2 до 50 символів")]
        [Display(Name = "Спеціалізація")]
        public string Specialization { get; set; } = string.Empty;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}