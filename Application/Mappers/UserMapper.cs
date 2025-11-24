using Application.ViewModels;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public static class UserMapper
    {
        public static UserViewModel ToResponse(this User user)
        {
            return new UserViewModel(user.Id, user.Name, user.Role, user.Surname, user.Email);
        }
    }
}
