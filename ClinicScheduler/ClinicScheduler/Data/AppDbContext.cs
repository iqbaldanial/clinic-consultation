using ClinicScheduler.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicScheduler.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<AppointmentSlot> AppointmentSlots => Set<AppointmentSlot>();
        public DbSet<Appointment> Appointments => Set<Appointment>();

    }
}
