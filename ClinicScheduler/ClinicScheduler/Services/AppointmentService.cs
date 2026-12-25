using ClinicScheduler.Contracts;
using ClinicScheduler.Models;
using Microsoft.Extensions.Options;

namespace ClinicScheduler.Services
{
    public class AppointmentService
    {
    }
    public class SchedulerSettings
    {
        public int MinLeadTimeHours { get; set; } = 2;
        public int DefaultSlotDurationMinutes { get; set; } = 30;
    }
    public interface IAppointmentService
    {
        IEnumerable<Doctor> GetDoctors();
        IEnumerable<AppointmentSlot> GetSlotsByDoctor(Guid doctorId, bool availableOnly = true);
        IEnumerable<Appointment> GetAppointments();
        BookingResult BookAppointment(BookAppointmentRequest request);
    }

    public class InMemoryAppointmentService : IAppointmentService
    {
        private readonly List<Doctor> _doctors = [];
        private readonly List<AppointmentSlot> _slots = [];
        private readonly List<Appointment> _appointments = [];
        private readonly SchedulerSettings _settings;
        private readonly object _lock = new(); // Basic thread safety for in-memory list

        public InMemoryAppointmentService(IOptions<SchedulerSettings> options)
        {
            _settings = options.Value;
            SeedData();
        }

        private void SeedData()
        {
            var drLee = new Doctor { Name = "Dr. Sarah Lee", Specialty = "General Practice" };
            var drTan = new Doctor { Name = "Dr. Amir Tan", Specialty = "Internal Medicine" };
            _doctors.AddRange([drLee, drTan]);

            var baseTime = DateTime.UtcNow.Date.AddDays(1).AddHours(2); // Tomorrow 10:00 AM MYT
            for (int i = 0; i < 4; i++)
            {
                var start = baseTime.AddMinutes(i * _settings.DefaultSlotDurationMinutes);
                var end = start.AddMinutes(_settings.DefaultSlotDurationMinutes);

                _slots.Add(new AppointmentSlot { DoctorId = drLee.Id, StartTimeUtc = start, EndTimeUtc = end });
                _slots.Add(new AppointmentSlot { DoctorId = drTan.Id, StartTimeUtc = start, EndTimeUtc = end });
            }
        }

        public IEnumerable<Doctor> GetDoctors() => _doctors;

        public IEnumerable<AppointmentSlot> GetSlotsByDoctor(Guid doctorId, bool availableOnly = true)
        {
            var query = _slots.Where(s => s.DoctorId == doctorId);
            if (availableOnly)
                query = query.Where(s => !s.IsBooked);

            return query.OrderBy(s => s.StartTimeUtc);
        }

        public IEnumerable<Appointment> GetAppointments() => _appointments.OrderByDescending(a => a.CreatedAtUtc);

        public BookingResult BookAppointment(BookAppointmentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.PatientName) || string.IsNullOrWhiteSpace(request.PatientEmail))
                return new BookingResult(false, "VALIDATION", "Patient name and email are required.", null);

            lock (_lock)
            {
                var slot = _slots.FirstOrDefault(s => s.Id == request.SlotId);
                if (slot is null)
                    return new BookingResult(false, "NOT_FOUND", "Slot not found.", null);

                if (slot.IsBooked)
                    return new BookingResult(false, "CONFLICT", "This slot has already been booked.", null);

                if (slot.StartTimeUtc < DateTime.UtcNow.AddHours(_settings.MinLeadTimeHours))
                    return new BookingResult(false, "VALIDATION", $"Appointments must be booked at least {_settings.MinLeadTimeHours} hours in advance.", null);

                slot.IsBooked = true;

                var appointment = new Appointment
                {
                    SlotId = slot.Id,
                    DoctorId = slot.DoctorId,
                    PatientName = request.PatientName.Trim(),
                    PatientEmail = request.PatientEmail.Trim()
                };

                _appointments.Add(appointment);
                return new BookingResult(true, null, null, appointment);
            }
        }
    }
}
