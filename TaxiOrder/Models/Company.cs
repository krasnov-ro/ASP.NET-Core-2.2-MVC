using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TaxiOrder.Models
{
    public class Company
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Поле Название не заполнено.")]
        [StringLength(100, ErrorMessage = "Название не может превышать 100 символов.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Поле Адрес не заполнено.")]
        [StringLength(100, ErrorMessage = "Адрес не может превышать 100 символов.")]
        public string Address { get; set; }

        [StringLength(100, ErrorMessage = "Детали не могут превышать 100 символов.")]
        public string Details { get; set; }

        [InverseProperty("CompanyFrom")]
        public ICollection<Order> OrderFrom { get; set; }

        [InverseProperty("CompanyTo")]
        public ICollection<Order> OrderTo { get; set; }
    }
}
