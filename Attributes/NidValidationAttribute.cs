using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace AssetManagement.Attributes
{
    public class NidValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string nid)
            {
                if (string.IsNullOrWhiteSpace(nid))
                {
                    return new ValidationResult("NID is required.");
                }

                if (nid.Length < 8)
                {
                    return new ValidationResult("NID must be at least 8 digits long.");
                }

                if (!nid.All(char.IsDigit))
                {
                    return new ValidationResult("NID must contain only digits.");
                }

                if (nid.All(c => c == nid[0]))
                {
                    return new ValidationResult("NID cannot be all the same number.");
                }
            }

            return ValidationResult.Success;
        }
    }
}