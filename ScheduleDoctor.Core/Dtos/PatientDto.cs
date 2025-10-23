namespace ScheduleDoctor.Core.Dtos
{
    public record class PatientDto(
        string FirstName,
        string LastName,
        string EmailAddress
    );
}
