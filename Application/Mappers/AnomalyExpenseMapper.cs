using Application.ViewModels;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public static class AnomalyExpenseMapper
    {
        public static AnomalyExpenseViewModel ToResponse(this AnomalyExpense anomalyExpense)
        {
            return new AnomalyExpenseViewModel(anomalyExpense.Id, anomalyExpense.PurchaseId, anomalyExpense.DetectedAt,
                anomalyExpense.Description);
        }
    }
}
