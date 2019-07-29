using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaxiOrder.Models;

namespace TaxiOrder.ViewModels
{
    public class EmployeesView
    {
        public ICollection<Employee> Employees { get; set; }
        public ICollection<User> Users { get; set; }
        public SelectList Divisions { get; set; }
        public int? DivisionId { get; set; }
        public PageView PageView { get; set; }
    }
}
