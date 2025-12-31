using System;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.Attributes
{
    public class BirthdateValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                // Let the [Required] attribute handle this case.
                return ValidationResult.Success;
            }

            if (value is DateTime birthdate)
            {
                if (birthdate > DateTime.Now)
                {
                    return new ValidationResult("Birthdate cannot be in the future.");
                }

                var age = DateTime.Now.Year - birthdate.Year;
                if (birthdate.Date > DateTime.Now.AddYears(-age))
                {
                    age--;
                }

                if (age < 18)
                {
                    return new ValidationResult("Employee must be at least 18 years old.");
                }
            }

            return ValidationResult.Success;
        }
    }
}