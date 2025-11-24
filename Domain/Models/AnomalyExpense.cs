using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class AnomalyExpense
    {
        public AnomalyExpense(Guid purchaseId, string description)
        {
            PurchaseId = purchaseId;
            Description = description;
        }

        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PurchaseId { get; set; }
        public DateTime DetectedAt { get; set; } = DateTime.Now;
        public string Description { get; set; } = null!;

        public Purchase Purchase { get; set; } = null!;
    }
}
