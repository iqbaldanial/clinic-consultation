using ClinicScheduler.Contracts;
using ClinicScheduler.Services;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace ClinicScheduler.Endpoints
{
    public static class ClinicEndpoints
    {

        // use IEndpointRouteBuilder to keep the endpoints separated from the Program.cs file
        public static void MapClinicEndpoints(this IEndpointRouteBuilder app)
        {
            var api = app.MapGroup("/api/v1");

            api.MapGet("/doctors", (EFAppointmentService appointmentService) =>
            {
                return Results.Ok(appointmentService.GetDoctors());
            });

            api.MapGet("/doctors/{doctorId:guid}/slots", (Guid doctorId, EFAppointmentService appointmentService, bool? availableOnly) =>
                Results.Ok(appointmentService.GetSlotsByDoctor(doctorId, availableOnly ?? true)))
                .WithTags("Doctors");

            api.MapGet("appointments", (EFAppointmentService appointmentService) =>
                Results.Ok(appointmentService.GetAppointments()))
                .WithTags("Appointments");

            api.MapGet("appointment/{appointmentId:guid}", (Guid appointmentId, EFAppointmentService appointmentService) =>
                        Results.Ok(appointmentService.GetAppointmentById(appointmentId)))
                .WithTags("Appointments");

            api.MapGet("appointment/{status}", (string status, EFAppointmentService appointmentService) =>
                        Results.Ok(appointmentService.GetAppointmentByStatus(status)))
                .WithTags("Appointments");

            api.MapPost("/appointments", (EFAppointmentService appointmentService, BookAppointmentRequest request) =>
            {
                BookingResult result = appointmentService.BookAppointment(request);
                if (!result.Success)
                {
                    return Results.BadRequest(new { result.ErrorCode, result.ErrorMessage });
                }
                return Results.Created("/api/v1/appointments", result.Appointment);
            })
            .WithTags("Appointments");

            api.MapPatch("/appointments/{appointmentId:guid}/cancel", (Guid appointmentId, EFAppointmentService appointmentService) =>
            {
                var result = appointmentService.CancelAppointment(appointmentId);
                if (!result.Success)
                {
                    return Results.BadRequest(new { result.ErrorCode, result.ErrorMessage });
                }
                return Results.Ok(result.Appointment);
            }).WithTags("Appointments");
        }
    }
}
