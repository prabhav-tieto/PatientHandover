namespace PatientHandover.Application.DTOs
{
    public class CreatePatientDto
    {
        public string NationalHealthcareId { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public DateOnly DateOfBirth { get; set; }

        public string Gender { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string? Address { get; set; }
    }
}