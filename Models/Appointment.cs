using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicApp.Models
{
    public class Appointment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Iм'я пацієнта обов'язкове")]
        [Display(Name = "Пацієнт")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Телефон пацієнта обов'язковий")]
        [Phone(ErrorMessage = "Введіть коректний номер телефону")]
        [Display(Name = "Телефон пацієнта")]
        public string PatientPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Дата та час обов'язкові")]
        [Display(Name = "Дата та час прийому")]
        public DateTime AppointmentDateTime { get; set; }

        [Display(Name = "Примітки")]
        public string? Notes { get; set; }

        [Required(ErrorMessage = "Лікар обов'язковий")]
        [Display(Name = "Лікар")]
        public int DoctorId { get; set; }

        [ForeignKey("DoctorId")]
        public virtual Doctor? Doctor { get; set; }
    }
}