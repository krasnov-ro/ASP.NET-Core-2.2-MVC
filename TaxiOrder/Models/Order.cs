using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TaxiOrder.Models
{
    public class Order
    {
        [Key]
        public Guid Id { get; set; }

        public Guid employee_Id_FK { get; set; }
        [ForeignKey(nameof(employee_Id_FK))]
        public Employee Employee { get; set; }

        public int FromFK { get; set; }
        [ForeignKey(nameof(FromFK))]
        public Company CompanyFrom { get; set; }

        public int ToFK { get; set; }
        [ForeignKey(nameof(ToFK))]
        public Company CompanyTo { get; set; }

        public DateTime Date { get; set; }
    }
}
