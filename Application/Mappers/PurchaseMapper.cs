using Application.ViewModels;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public static class PurchaseMapper
    {
        public static PurchaseViewModel ToResponse(this Purchase purchase)
        {
            return new PurchaseViewModel(purchase.Id, purchase.UserId, purchase.CreatedAt, purchase.CategoryId,
                purchase.Title, purchase.Description, purchase.Status, purchase.RequestedAmount);
        }
    }
}
