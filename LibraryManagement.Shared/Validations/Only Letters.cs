using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace Shared.Validations
{
    public class Only_Letters:ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string text = value.ToString()!;
            if (Regex.IsMatch(text,@"^[A-Za-z\s]+$")) 
            {
                return ValidationResult.Success;

            }
            return new ValidationResult(ErrorMessage ?? "Only Letter And Space Allowed");


        }




    }
}
