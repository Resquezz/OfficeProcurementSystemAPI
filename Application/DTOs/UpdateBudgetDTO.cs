using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class UpdateBudgetDTO
    {
        [Required(ErrorMessage = "Budget ID is mandatory.")]
        public Guid Id { get; set; }
        public decimal? GeneralAmount { get; set; }
        public decimal? AvailableAmount { get; set; }
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 50 characters long.")]
        public string? Name { get; set; } = null!;
    }
}
