using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class DeleteReportDTO
    {
        [Required(ErrorMessage = "Expense report ID is mandatory.")]
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
