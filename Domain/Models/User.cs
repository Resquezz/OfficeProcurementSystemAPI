using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class User
    {
        public User(string name, string surname, Role role, string email, string passwordHash)
        {
            Name = name;
            Surname = surname;
            Role = role;
            Email = email;
            PasswordHash = passwordHash;
        }

        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public Role Role { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public List<Purchase>? Purchases { get; set; }
    }
}
