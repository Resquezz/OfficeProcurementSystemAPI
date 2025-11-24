using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CreateAnomalyExpenseDTO
    {
        [Required(ErrorMessage = "Purchase ID is mandatory.")]
        public Guid PurchaseId { get; set; }
        [Required(ErrorMessage = "Description is mandatory.")]
        [StringLength(200, ErrorMessage = "The description must be up to 200 characters long.")]
        public string Description { get; set; } = null!;
    }
}
