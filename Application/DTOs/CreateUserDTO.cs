using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CreateUserDTO
    {
        [Required(ErrorMessage = "Name is mandatory.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 50 characters long.")]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Surname is mandatory.")]
        [StringLength(50, ErrorMessage = "The surname must be up to 50 characters long.")]
        public string Surname { get; set; } = null!;
        [Required(ErrorMessage = "Role is mandatory.")]
        [Range(0, 2, ErrorMessage = "Role must be in range 0 to 2")]
        public Role Role { get; set; }
        [Required(ErrorMessage = "Surname is mandatory.")]
        [StringLength(50, ErrorMessage = "The email must be up to 50 characters long.")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "Password is mandatory.")]
        [StringLength(50, MinimumLength = 8, ErrorMessage = "The password must be between 8 and 50 characters long.")]
        public string Password { get; set; } = null!;
    }
}
