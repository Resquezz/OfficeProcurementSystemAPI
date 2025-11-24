using Application.ViewModels;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public static class SupplierMapper
    {
        public static SupplierViewModel ToResponse(this Supplier supplier)
        {
            return new SupplierViewModel(supplier.Id, supplier.Name, supplier.ContactInfo, supplier.CategoryId);
        }
    }
}
