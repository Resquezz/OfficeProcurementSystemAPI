using Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class UpdateSupplierDTO
    {
        [Required(ErrorMessage = "Supplier ID is mandatory.")]
        public Guid Id { get; set; }
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 100 characters long.")]
        public string? Name { get; set; }
        [StringLength(200, ErrorMessage = "The contact info must be up to 200 characters long.")]
        public string? ContactInfo { get; set; }
        public Guid? CategoryId { get; set; }
    }
}
