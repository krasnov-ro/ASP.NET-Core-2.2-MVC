using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaxiOrder.Data;
using TaxiOrder.Models;
using TaxiOrder.ViewModels;
using TaxiOrder.Extensions;
using Microsoft.AspNetCore.Identity;

namespace TaxiOrder.Controllers
{
    [Authorize]
    public class EmployeesController : BaseController
    {
        private readonly ApplicationContext _context;
        private readonly UserManager<User> _userManager;

        public EmployeesController(ApplicationContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? DivisionId, string name, string sortProp, SortDirection? sortDir, int page = 1)
        {
            int pageSize = 10;

            IQueryable<Employee> employees = _context.Employees
                .Include(d => d.Division)
                .Include(u => u.User)
                .Include(p => p.Position);

            if (DivisionId != null && DivisionId != 0)
            {
                employees = employees.Where(e => e.DivisionFK == DivisionId);
            }
            if (!String.IsNullOrEmpty(name))
            {
                employees = employees.Where(p => p.FirstName.Contains(name));
            }

            employees = ApplySorting(employees, sortProp, sortDir);

            var sql = employees.ToSql();


            var count = await employees.CountAsync();
            var items = await employees.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            EmployeesView viewModel = new EmployeesView
            {
                PageView = new PageView(count, page, pageSize),
                Divisions = new SelectList(_context.Divisions.OrderBy(p => p.Name), "Id", "Name"),
                Employees = items
            };

            ViewData["CurrentSorting"] = new SortParams() { SortProperty = sortProp, SortDirection = sortDir ?? SortDirection.Asc };
            ViewData["DivisionId"] = DivisionId;
            return View(viewModel);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.Division)
                .Include(e => e.Position)
                .Include(e => e.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        [Authorize(Roles = "Admin, Moderator")]
        public IActionResult Create()
        {
            ViewData["Login"] = User.Identity.Name;
            ViewData["DivisionFK"] = new SelectList(_context.Divisions, "Id", "Name");
            ViewData["PositionFK"] = new SelectList(_context.Positions, "Id", "Name");
            ViewData["user_Id_FK"] = new SelectList(_context.Users, "Id", "UserName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,user_Id_FK,LastName,FirstName,Patronymic,PhoneNumber, Age, DateOfBirth,DivisionFK,PositionFK, Date, Login")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                employee.Id = Guid.NewGuid();
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DivisionFK"] = new SelectList(_context.Divisions, "Id", "Name", employee.DivisionFK);
            ViewData["PositionFK"] = new SelectList(_context.Positions, "Id", "Name", employee.PositionFK);
            ViewData["user_Id_FK"] = new SelectList(_context.Users, "Id", "UserName", employee.user_Id_FK);
            return View(employee);
        }

        public IActionResult Edit(Guid? id)
        {
            ViewData["Login"] = User.Identity.Name;
            if (id == null)
            {
                return NotFound();
            }

            var employee = _context.Employees
                .Include(e => e.User)
                .SingleOrDefault(e => e.Id == id.Value);

            if (employee.User.UserName == User.Identity.Name || User.IsInRole("Admin"))
            {
                if (employee == null)
                {
                    return NotFound();
                }

                ViewData["UserId"] = employee.user_Id_FK;
                ViewData["DivisionFK"] = new SelectList(_context.Divisions, "Id", "Name", employee.DivisionFK);
                ViewData["PositionFK"] = new SelectList(_context.Positions, "Id", "Name", employee.PositionFK);
                ViewData["user_Id_FK"] = new SelectList(_context.Users, "Id", "UserName", employee.user_Id_FK);
            }
            else if (employee.User.UserName != User.Identity.Name)
            {
                return Forbid();
            }

            return View(employee);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,user_Id_FK,LastName,FirstName,Patronymic,PhoneNumber,Age, DateOfBirth,DivisionFK,PositionFK,Date, Login")] Employee employee)
        {
            if (id != employee.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    

                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.Id))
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
            ViewData["DivisionFK"] = new SelectList(_context.Divisions, "Id", "Name", employee.DivisionFK);
            ViewData["PositionFK"] = new SelectList(_context.Positions, "Id", "Name", employee.PositionFK);
            ViewData["user_Id_FK"] = new SelectList(_context.Users, "Id", "UserName", employee.user_Id_FK);
            return View(employee);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            var employee = _context.Employees
                .Include(e => e.User)
                .SingleOrDefault(e => e.Id == id.Value);

            if (User.Identity.Name == employee.User.UserName || User.IsInRole("Admin"))
            {
                if (id == null)
                {
                    return NotFound();
                }
                var employees = await _context.Employees
                .Include(e => e.Division)
                .Include(e => e.Position)
                .Include(e => e.User)
                .FirstOrDefaultAsync(m => m.Id == id);

                if (employees == null)
                {
                    return NotFound();
                }
                return View(employees);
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
            var employee = await _context.Employees.FindAsync(id);
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(Guid id)
        {
            return _context.Employees.Any(e => e.Id == id);
        }
    }
}
