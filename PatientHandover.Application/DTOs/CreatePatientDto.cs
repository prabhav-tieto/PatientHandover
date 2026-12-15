
using System.ComponentModel.DataAnnotations;

namespace PatientHandover.Application.DTOs
{
    public class CreatePatientDto
    {
        [Required(ErrorMessage = "National Healthcare ID is required.")]
        [StringLength(20, MinimumLength = 5)]
        public string NationalHealthcareId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        [CustomValidation(typeof(CreatePatientDto), nameof(ValidateDateOfBirth))]
        public DateOnly DateOfBirth { get; set; }

        public static ValidationResult? ValidateDateOfBirth(
            DateOnly dateOfBirth,
            ValidationContext context)
        {
            if (dateOfBirth == default)
                return new ValidationResult("Date of birth is required.");

            if (dateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
                return new ValidationResult("Date of birth cannot be in the future.");

            return ValidationResult.Success;
        }

        [Required(ErrorMessage = "Gender is required.")]
        [RegularExpression("^(Male|Female|Other)$",
            ErrorMessage = "Gender must be Male, Female, or Other.")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact number is required.")]
        [RegularExpression(@"^\+?[0-9]{7,15}$",
            ErrorMessage = "Enter a valid contact number.")]
        public string ContactNumber { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }
    }
}
