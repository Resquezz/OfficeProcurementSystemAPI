using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CreatePurchaseDTO
    {
        [Required(ErrorMessage = "User ID is mandatory.")]
        public Guid UserId { get; set; }
        [Required(ErrorMessage = "Category ID is mandatory.")]
        public Guid CategoryId { get; set; }
        [Required(ErrorMessage = "Title is mandatory.")]
        [StringLength(200, ErrorMessage = "The title must be up to 200 characters long.")]
        public string Title { get; set; } = null!;
        [Required(ErrorMessage = "Description is mandatory.")]
        [StringLength(200, ErrorMessage = "The description must be up to 200 characters long.")]
        public string Description { get; set; } = null!;
        [Required(ErrorMessage = "Request amount is mandatory.")]
        public decimal RequestedAmount { get; set; }
    }
}
