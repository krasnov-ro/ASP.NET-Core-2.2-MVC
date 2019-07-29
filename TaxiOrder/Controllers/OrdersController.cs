using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaxiOrder.Data;
using TaxiOrder.Extensions;
using TaxiOrder.Models;
using TaxiOrder.ViewModels;

namespace TaxiOrder.Controllers
{
    [Authorize]
    public class OrdersController : BaseController
    {
        private readonly ApplicationContext _context;
        private readonly UserManager<User> _userManager;

        public OrdersController(ApplicationContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult NonEmployees()
        {
            return View();
        }


        public async Task<IActionResult> Index(Guid? EmployeeId, string sortProp, SortDirection? sortDir, int page = 1)
        {
            int pageSize = 10;

            var user = await _userManager
                .FindByNameAsync(User.Identity.Name);

            var employee = _context.Employees
                .SingleOrDefault(p => p.user_Id_FK == user.Id);

            if(employee ==null)
            {
                return RedirectToAction(nameof(NonEmployees));
            }

            var applicationContext = _context.Orders
                .Include(o => o.CompanyFrom)
                .Include(o => o.CompanyTo)
                .Include(o => o.Employee.User)
                .AsQueryable();

            if (EmployeeId == null)
            {
                EmployeeId = employee.Id;
            }
            if (EmployeeId != Guid.Empty)
            {
                applicationContext = applicationContext.Where(p => p.employee_Id_FK == EmployeeId);
            }

            applicationContext = ApplySorting(applicationContext, sortProp, sortDir);



            var count = await applicationContext.CountAsync();
            applicationContext = applicationContext.Skip((page - 1) * pageSize).Take(pageSize);

            var ordersView = new OrdersView
            {
                Orders = await applicationContext.ToListAsync(),
                Employees = new SelectList(_context.Employees.OrderBy(p => p.FullName), "Id", "FullName", employee.Id),
                PageView = new PageView(count, page, pageSize),
            };

            ViewData["CurrentSorting"] = new SortParams() { SortProperty = sortProp, SortDirection = sortDir ?? SortDirection.Asc };
            ViewData["EmployeeId"] = EmployeeId;
            return View(ordersView);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.CompanyFrom)
                .Include(o => o.CompanyTo)
                .Include(o => o.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        public async Task<IActionResult> Create()
        {
            var user = await _userManager
                .FindByNameAsync(User.Identity.Name);
            var employee = _context.Employees
               .SingleOrDefault(p => p.user_Id_FK == user.Id);

            ViewData["EmployeeId"] = employee.Id;
            ViewData["FromFK"] = new SelectList(_context.Companies, "Id", "Name");
            ViewData["ToFK"] = new SelectList(_context.Companies, "Id", "Name");
            ViewData["employee_Id_FK"] = new SelectList(_context.Employees, "Id", "FullName", employee.Id);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,employee_Id_FK,FromFK,ToFK,Date")] Order order)
        {
            if (ModelState.IsValid)
            {
                order.Id = Guid.NewGuid();
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FromFK"] = new SelectList(_context.Companies, "Id", "Name", order.FromFK);
            ViewData["ToFK"] = new SelectList(_context.Companies, "Id", "Name", order.ToFK);
            ViewData["employee_Id_FK"] = new SelectList(_context.Employees, "Id", "FullName", order.employee_Id_FK);
            return View(order);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var ord = await _context.Orders
                .Include(o => o.CompanyFrom)
                .Include(o => o.CompanyTo)
                .Include(o => o.Employee.User)
                .SingleOrDefaultAsync(m => m.Id == id);

            if (ord.Employee.User.UserName == User.Identity.Name || User.IsInRole("Admin"))
            {
                if (ord == null)
                {
                    return NotFound();
                }

                ViewData["EmployeeId"] = ord.employee_Id_FK;
                ViewData["FromFK"] = new SelectList(_context.Companies, "Id", "Name", ord.FromFK);
                ViewData["ToFK"] = new SelectList(_context.Companies, "Id", "Name", ord.ToFK);
                ViewData["employee_Id_FK"] = new SelectList(_context.Employees, "Id", "FullName", ord.employee_Id_FK);
            }
            else if (ord.Employee.User.UserName != User.Identity.Name)
            {
                return Forbid();
            }
            return View(ord);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,employee_Id_FK,FromFK,ToFK,Date")] Order order)
        {
            if (id != order.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["FromFK"] = new SelectList(_context.Companies, "Id", "Name", order.FromFK);
            ViewData["ToFK"] = new SelectList(_context.Companies, "Id", "Name", order.ToFK);
            ViewData["employee_Id_FK"] = new SelectList(_context.Employees, "Id", "FullName", order.employee_Id_FK);
            return View(order);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            var ord = _context.Orders
                .Include(o => o.CompanyFrom)
                .Include(o => o.CompanyTo)
                .Include(o => o.Employee.User)
                .SingleOrDefault(o => o.Id == id.Value);

            if (ord.Employee.User.UserName == User.Identity.Name || User.IsInRole("Admin"))
            {
                if (id == null)
                {
                    return NotFound();
                }
                var order = await _context.Orders
                    .Include(o => o.CompanyFrom)
                    .Include(o => o.CompanyTo)
                    .Include(o => o.Employee.User)
                    .FirstOrDefaultAsync(m => m.Id == id);
                if (order == null)
                {
                    return NotFound();
                }

                return View(order);
            }
            else
            {
                return Forbid();
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var order = _context.Orders
                .Include(o => o.CompanyFrom)
                .Include(o => o.CompanyTo)
                .Include(o => o.Employee.User)
                .SingleOrDefault(o => o.Id == id);
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(Guid id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}
