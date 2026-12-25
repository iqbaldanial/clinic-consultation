namespace ClinicScheduler.Models
{
    public class Doctor
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public required string Name { get; init; }
        public required string Specialty { get; init; }
    }
}
