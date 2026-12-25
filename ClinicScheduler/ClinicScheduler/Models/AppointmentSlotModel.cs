using System.ComponentModel.DataAnnotations;

namespace ClinicScheduler.Models
{
    public class AppointmentSlot
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Guid DoctorId { get; init; }
        public DateTime StartTimeUtc { get; init; }
        public DateTime EndTimeUtc { get; init; }
        public bool IsBooked { get; set; }

    }
}
