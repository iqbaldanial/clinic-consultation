using ClinicScheduler.Data;
using ClinicScheduler.Contracts;
using ClinicScheduler.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicScheduler.Services
{
    public class EFAppointmentService(AppDbContext dbContext)
    {
        public async Task<List<Doctor>> GetDoctorsAsync()
        {
            return await dbContext.Doctors
                .AsNoTracking()
                .ToListAsync();
        }

        public List<Doctor> GetDoctors()
        {
            return dbContext.Doctors
                .AsNoTracking()
                .ToList();
        }

        public List<AppointmentSlot> GetSlotsByDoctor(Guid doctorId, bool availableOnly = true)
        {
            return dbContext.AppointmentSlots
                .Where(a => a.DoctorId == doctorId && (!availableOnly || !a.IsBooked))
                .AsNoTracking()
                .ToList();
        }

        public List<Appointment> GetAppointments()
        {
            return dbContext.Appointments
                .AsNoTracking()
                .ToList();
        }

        public Appointment? GetAppointmentById(Guid appointmentId)
        {
            return dbContext.Appointments
                .Where(a => a.Id == appointmentId)
                .AsNoTracking()
                .FirstOrDefault();
        }

        public List<Appointment> GetAppointmentByStatus(string status)
        {
            return dbContext.Appointments
                .Where(a => a.Status == status)
                .AsNoTracking()
                .ToList();
        }

        public BookingResult BookAppointment(BookAppointmentRequest request)
        {
            if(string.IsNullOrEmpty(request.PatientEmail) || string.IsNullOrEmpty(request.PatientName))
            {
                return new BookingResult(false, "InvalidInput", "Patient name and email are required.", null);
            }

            var slot = dbContext.AppointmentSlots.Where(s => s.Id == request.SlotId).FirstOrDefault();
            if(slot == null)
            {
                return new BookingResult(false, "SlotNotFound", "The specified appointment slot does not exist.", null);
            }
            if(slot.IsBooked)
            {
                return new BookingResult(false, "SlotAlreadyBooked", "The specified appointment slot is already booked.", null);
            }
            slot.IsBooked = true;
            var appointment = new Appointment
            {
                SlotId = slot.Id,
                DoctorId = slot.DoctorId,
                PatientName = request.PatientName,
                PatientEmail = request.PatientEmail,
                Status = "Booked",
                CreatedAtUtc = DateTime.UtcNow
            };

            dbContext.Appointments.Add(appointment);
            dbContext.SaveChanges();

            return new BookingResult(true, "Success", "Appointment booked successfully.", appointment);
        }

        public BookingResult CancelAppointment(Guid appointmentId)
        {
            var appointment = dbContext.Appointments.FirstOrDefault(a => a.Id == appointmentId);

            if(appointment == null)
            {
                return new BookingResult(false, "AppointmentNotFound", "The specified appointment does not exist.", null);
            }

            if(appointment.Status == "Cancelled")
            {
                return new BookingResult(false, "AppointmentHadCancelled", "Appointment is already cancelled.", null);
            }
            var slot = dbContext.AppointmentSlots.FirstOrDefault(s => s.Id == appointment.SlotId);

            if(slot == null)
            {
                return new BookingResult(false, "SlotNotFound", "The appointment slot associated with this appointment does not exist.", null);
            }

            slot.IsBooked = false;
            appointment.Status = "Cancelled";
            dbContext.SaveChanges();

            return new BookingResult(true, "Success", "Appointment cancelled successfully.", null);

        }
    }
}
