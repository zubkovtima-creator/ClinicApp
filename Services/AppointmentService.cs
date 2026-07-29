using Microsoft.EntityFrameworkCore;
using ClinicApp.Data;
using ClinicApp.Models;

namespace ClinicApp.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly AppDbContext _context;

        public AppointmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Appointment>> GetAllAppointmentsAsync()
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync();
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Appointment?> CreateAppointmentAsync(Appointment appointment)
        {
            var isAvailable = await IsSlotAvailableAsync(appointment.DoctorId, appointment.AppointmentDateTime);
            if (!isAvailable) return null;

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
            return appointment;
        }

        public async Task<Appointment?> UpdateAppointmentAsync(int id, Appointment appointment)
        {
            if (id != appointment.Id) return null;

            var existing = await _context.Appointments.FindAsync(id);
            if (existing == null) return null;

            if (existing.DoctorId != appointment.DoctorId || 
                existing.AppointmentDateTime != appointment.AppointmentDateTime)
            {
                var isAvailable = await IsSlotAvailableAsync(appointment.DoctorId, appointment.AppointmentDateTime);
                if (!isAvailable) return null;
            }

            existing.PatientName = appointment.PatientName;
            existing.PatientPhone = appointment.PatientPhone;
            existing.AppointmentDateTime = appointment.AppointmentDateTime;
            existing.Notes = appointment.Notes;
            existing.DoctorId = appointment.DoctorId;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return false;

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId)
        {
            return await _context.Appointments
                .Where(a => a.DoctorId == doctorId)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync();
        }

        public async Task<bool> IsSlotAvailableAsync(int doctorId, DateTime dateTime)
        {
            return !await _context.Appointments
                .AnyAsync(a => a.DoctorId == doctorId && a.AppointmentDateTime == dateTime);
        }

        public async Task<DateTime?> FindAvailableSlotAsync(int doctorId, DateTime requestedDateTime)
        {
            if (await IsSlotAvailableAsync(doctorId, requestedDateTime))
            {
                return requestedDateTime;
            }

            var startTime = requestedDateTime.Date.AddHours(8);
            var endTime = requestedDateTime.Date.AddHours(18);

            for (var time = startTime; time < endTime; time = time.AddMinutes(30))
            {
                if (time < DateTime.Now) continue;

                if (await IsSlotAvailableAsync(doctorId, time))
                {
                    return time;
                }
            }

            for (int day = 1; day <= 7; day++)
            {
                var date = requestedDateTime.Date.AddDays(day);
                for (var time = date.AddHours(8); time < date.AddHours(18); time = time.AddMinutes(30))
                {
                    if (await IsSlotAvailableAsync(doctorId, time))
                    {
                        return time;
                    }
                }
            }

            return null;
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsForDateAsync(DateTime date)
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .Where(a => a.AppointmentDateTime.Date == date.Date)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync();
        }
    }
}