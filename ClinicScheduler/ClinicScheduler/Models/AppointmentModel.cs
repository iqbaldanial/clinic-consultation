namespace ClinicScheduler.Models
{
    public class Appointment
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Guid SlotId { get; init; }
        public Guid DoctorId { get; init; }
        public required string PatientName { get; init; }
        public required string PatientEmail { get; init; }
        public string Status { get; set; } = "Upcoming";
        public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
    }
}
