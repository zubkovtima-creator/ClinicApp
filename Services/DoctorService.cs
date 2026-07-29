using Microsoft.EntityFrameworkCore;
using ClinicApp.Data;
using ClinicApp.Models;

namespace ClinicApp.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly AppDbContext _context;

        public DoctorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsAsync()
        {
            return await _context.Doctors.Include(d => d.Appointments).ToListAsync();
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            return await _context.Doctors
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Doctor> CreateDoctorAsync(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
            return doctor;
        }

        public async Task<Doctor?> UpdateDoctorAsync(int id, Doctor doctor)
        {
            if (id != doctor.Id) return null;

            var existing = await _context.Doctors.FindAsync(id);
            if (existing == null) return null;

            existing.FullName = doctor.FullName;
            existing.Phone = doctor.Phone;
            existing.Specialization = doctor.Specialization;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteDoctorAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return false;

            var appointments = await _context.Appointments.Where(a => a.DoctorId == id).ToListAsync();
            _context.Appointments.RemoveRange(appointments);

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Appointment>> GetDoctorAppointmentsAsync(int doctorId)
        {
            return await _context.Appointments
                .Where(a => a.DoctorId == doctorId)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync();
        }
    }
}