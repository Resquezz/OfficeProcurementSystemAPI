using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Purchase
    {
        public Purchase(Guid userId, Guid categoryId, string title, string description, decimal requestedAmount)
        {
            UserId = userId;
            CategoryId = categoryId;
            Title = title;
            Description = description;
            RequestedAmount = requestedAmount;
        }

        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Guid CategoryId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public Status Status { get; set; } = Status.Pending;
        public decimal RequestedAmount { get; set; }

        public Category Category { get; set; } = null!;
        public User User { get; set; } = null!;
        public List<AnomalyExpense> AnomalyExpenses { get; set; }
    }
}
