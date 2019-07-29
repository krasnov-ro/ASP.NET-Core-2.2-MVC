using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaxiOrder.Models;

namespace TaxiOrder.ViewModels
{
    public class CompaniesView
    {
        public ICollection<Company> Companies { get; set; }
        public PageView PageView { get; set; }
    }
}
