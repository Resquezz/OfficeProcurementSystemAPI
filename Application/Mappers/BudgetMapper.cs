using Application.ViewModels;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public static class BudgetMapper
    {
        public static BudgetViewModel ToResponse(this Budget budget)
        {
            return new BudgetViewModel(budget.Id, budget.GeneralAmount, budget.AvailableAmount, budget.Name);
        }
    }
}
