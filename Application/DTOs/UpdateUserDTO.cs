using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class UpdateUserDTO
    {
        [Required(ErrorMessage = "User ID is mandatory.")]
        public Guid Id { get; set; }
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 50 characters long.")]
        public string? Name { get; set; }
        [StringLength(50, ErrorMessage = "The surname must be up to 50 characters long.")]
        public string? Surname { get; set; }
        [Range(0, 2, ErrorMessage = "Role must be in range 0 to 2")]
        public Role? Role { get; set; }
        [StringLength(50, ErrorMessage = "The email must be up to 50 characters long.")]
        public string? Email { get; set; }
    }
}
