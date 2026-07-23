using Shared.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Principal;
using System.Text;

namespace Shared.DTO.AuthDTOs
{
    public class RegisterUserDTO
    {
        [RequiredFields]
        [StringLength(20)]
        public string UserName { get; set; }
        [EmailAddress]

        public string Email { get; set; }
        [RequiredFields]
        public string Password { get; set; }
        [Required]
        public string Role {  get; set; }





    }
}
