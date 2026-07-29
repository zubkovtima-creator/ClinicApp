using Microsoft.EntityFrameworkCore;
using ClinicApp.Models;

namespace ClinicApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new { a.DoctorId, a.AppointmentDateTime })
                .IsUnique();

            modelBuilder.Entity<Appointment>()
                .Property(a => a.AppointmentDateTime)
                .HasColumnType("datetime2");
        }
    }
}