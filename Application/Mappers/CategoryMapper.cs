using Application.ViewModels;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public static class CategoryMapper
    {
        public static CategoryViewModel ToResponse(this Category category)
        {
            return new CategoryViewModel(category.Id, category.Name);
        }
    }
}
