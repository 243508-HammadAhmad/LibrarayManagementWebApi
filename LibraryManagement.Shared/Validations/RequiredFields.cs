using System;
using System.ComponentModel.DataAnnotations;

namespace Shared.Validations
{
    
    public class RequiredFields : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            
            if (value == null)
            {
                return new ValidationResult(ErrorMessage ?? "All Fields Are Required");
            }

          if (value is string text)
            {
                if (string.IsNullOrWhiteSpace(text))
                {
                    return new ValidationResult(ErrorMessage ?? "All Fields Are Required");
                }
            }

            
            return ValidationResult.Success;
        }
    }
}
