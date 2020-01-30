using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TaxiOrder.Models
{
    public class PersonalAccount
    {
        [Key]
        [InverseProperty("Id")]
        public ICollection<User> Id { get; set; }
    }
}
