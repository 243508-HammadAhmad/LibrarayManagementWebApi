using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Shared.DTO;

namespace Shared.Validations
{
    public class Positive_No:ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            decimal price = (decimal)value;
            if (price<= 0)
            {
                return new ValidationResult("Should  Be Positive");
            }
            return ValidationResult.Success;
        }

    }
}
