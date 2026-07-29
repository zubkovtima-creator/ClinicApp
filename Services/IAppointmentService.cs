using ClinicApp.Models;

namespace ClinicApp.Services
{
    public interface IAppointmentService
    {
        Task<IEnumerable<Appointment>> GetAllAppointmentsAsync();
        Task<Appointment?> GetAppointmentByIdAsync(int id);
        Task<Appointment?> CreateAppointmentAsync(Appointment appointment);
        Task<Appointment?> UpdateAppointmentAsync(int id, Appointment appointment);
        Task<bool> DeleteAppointmentAsync(int id);
        Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId);
        Task<bool> IsSlotAvailableAsync(int doctorId, DateTime dateTime);
        Task<DateTime?> FindAvailableSlotAsync(int doctorId, DateTime requestedDateTime);
        Task<IEnumerable<Appointment>> GetAppointmentsForDateAsync(DateTime date);
    }
}