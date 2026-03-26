using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models.Validation
{
    /// <summary>
    /// Validates that the Description field contains multiple lines (at least one newline character).
    /// If the field is null or empty, validation passes (optional field).
    /// </summary>
    public class MultiLineDescriptionAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return ValidationResult.Success; // Optional field

            var str = value.ToString()!;
            if (str.Contains('\n') || str.Contains("\r\n"))
                return ValidationResult.Success;

            return new ValidationResult(
                ErrorMessage ?? "Description must contain multiple lines.");
        }
    }
}
