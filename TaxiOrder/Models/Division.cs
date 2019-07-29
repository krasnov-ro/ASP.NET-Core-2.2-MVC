using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TaxiOrder.Models
{
    public class Division
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Поле Название не заполнено.")]
        [StringLength(100, ErrorMessage = "Название не может превышать 100 символов.")]
        public string Name { get; set; }

        [StringLength(100, ErrorMessage = "Детали не могут превышать 100 символов.")]
        public string Details { get; set; }

        public ICollection<Employee> Employees { get; set; }

    }
}
