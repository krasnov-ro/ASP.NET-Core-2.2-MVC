using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TaxiOrder.Models
{
    public class User : IdentityUser<Guid>
    {
        [Required(ErrorMessage = "Поле Логин не заполнено.")]
        override public string  UserName { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}
