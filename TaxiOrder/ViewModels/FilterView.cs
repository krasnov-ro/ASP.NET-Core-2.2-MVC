using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaxiOrder.Models;

namespace TaxiOrder.ViewModels
{
    public class FilterView
    {
        public FilterView(List<Division> divisions, int? division)
        {
            // устанавливаем начальный элемент, который позволит выбрать всех
            divisions.Insert(0, new Division { Name = "Все", Id = 0 });
            Divisions = new SelectList(divisions, "Id", "Name", division);
            SelectedDivision = division;
        }
        public SelectList Divisions { get; private set; } // список отделов
        public int? SelectedDivision { get; private set; }   // выбранный отдел
    }
}
