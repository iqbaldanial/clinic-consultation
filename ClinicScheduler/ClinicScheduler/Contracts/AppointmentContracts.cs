namespace ClinicScheduler.Contracts
{
    public record BookAppointmentRequest(
    Guid SlotId,
    string PatientName,
    string PatientEmail);

    public record BookingResult(
        bool Success,
        string? ErrorCode,
        string? ErrorMessage,
        object? Appointment);
}
