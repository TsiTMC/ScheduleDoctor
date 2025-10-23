namespace ScheduleDoctor.Core.Dtos
{
    public record class AppointmentScheduleDto(
        string Title,
        string? Description,
        DateTime StartTime,
        int SlotInMinutes,
        int DoctorId,
        int PatientId
    );
}
