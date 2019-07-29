using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TaxiOrder.ViewModels
{
    public class LoginView
    {
        [Required(ErrorMessage = "Поле Логин не заполнено.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Поле Пароль не заполнено.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
