using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class UpdatePurchaseDTO
    {
        [Required(ErrorMessage = "Purchase ID is mandatory.")]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? UserId { get; set; }
        public Guid? CategoryId { get; set; }
        [StringLength(200, ErrorMessage = "The title must be up to 200 characters long.")]
        public string? Title { get; set; } = null!;
        [StringLength(200, ErrorMessage = "The description must be up to 200 characters long.")]
        public string? Description { get; set; } = null!;
        [Range(0, 2, ErrorMessage = "Status must be in range 0 to 4")]
        public Status? Status { get; set; } = Domain.Enums.Status.Pending;
        public decimal? RequestedAmount { get; set; }
    }
}
