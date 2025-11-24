using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class ExpenseReport
    {
        public ExpenseReport(string name, Guid budgetId, Guid userId, decimal totalExpenses)
        {
            Name = name;
            BudgetId = budgetId;
            UserId = userId;
            TotalExpenses = totalExpenses;
        }

        public Guid Id { get; set; } = Guid.NewGuid();
        [Required(ErrorMessage = "Name is mandatory.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 50 characters long.")]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Budget ID is mandatory.")]
        public Guid BudgetId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [Required(ErrorMessage = "User ID is mandatory.")]
        public Guid UserId { get; set; }
        [Required(ErrorMessage = "Total expenses is mandatory.")]
        public decimal TotalExpenses { get; set; }

        public Budget Budget { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
