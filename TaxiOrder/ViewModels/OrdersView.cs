using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaxiOrder.Models;

namespace TaxiOrder.ViewModels
{
    public class OrdersView
    {
        public ICollection<Order> Orders { get; set; }
        public SelectList Employees { get; set; }
        public Guid? EmployeeId { get; set; }
        public PageView PageView { get; set; }
    }
}
