using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace Shared.Validations
{
    public class OnlyDigits:ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string id = value.ToString()!;


            if (value == null)
            {
                return ValidationResult.Success;
            }


            if (Regex.IsMatch(id, @"^\d+$"))
            {
                return ValidationResult.Success;



            }
            return new ValidationResult(
                ErrorMessage??"Only Digts Allowed In ID");






        }





    }
}
