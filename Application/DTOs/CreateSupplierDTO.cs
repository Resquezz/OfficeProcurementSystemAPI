using Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CreateSupplierDTO
    {
        [Required(ErrorMessage = "Name is mandatory.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 100 characters long.")]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Name is mandatory.")]
        [StringLength(200, ErrorMessage = "The contact info must be up to 200 characters long.")]
        public string ContactInfo { get; set; } = null!;
        [Required(ErrorMessage = "Category ID is mandatory.")]
        public Guid CategoryId { get; set; }
    }
}
