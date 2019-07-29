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
using TaxiOrder.Models;
using TaxiOrder.ViewModels;

namespace TaxiOrder.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {

        private readonly ApplicationContext _context;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        const string defaultDomainSuffix = "@asoft.local";

        public UsersController(ApplicationContext context, RoleManager<IdentityRole<Guid>> roleManager, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 10;
            var applicationContext = _context.Users
                .OrderBy(p => p.UserName)
                .AsQueryable();


            var count = await _context.Users.CountAsync();
            applicationContext = applicationContext.Skip((page - 1) * pageSize).Take(pageSize);

            var usersView = new UsersView
            {
                Users = await applicationContext.ToListAsync(),
                PageView = new PageView(count, page, pageSize)
            };

            return View(usersView);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,UserName")] User user)
        {
            if (ModelState.IsValid)
            {
                user.UserName = string.Concat(user.UserName, defaultDomainSuffix);
                await _userManager.CreateAsync(user);
                await _userManager.AddToRoleAsync(user, "User");
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            User user = await _userManager.FindByIdAsync(id.ToString());
            if (user != null)
            {
                // получем список ролей пользователя
                ViewData["userRoles"] = await _userManager.GetRolesAsync(user);
                ViewData["allRoles"] = _roleManager.Roles.Select(p => p.Name).ToArray();

                return View(user);
            }
            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, List<string> roles, [Bind("Id,UserName, SecurityStamp")] User user)
        {
            if (id != user.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var dbUser = await _userManager.FindByIdAsync(id.ToString());
                    dbUser.UserName = user.UserName;
                    await _userManager.UpdateAsync(dbUser);
                    // получаем пользователя
                    if (dbUser != null)
                    {
                        // получем список ролей пользователя
                        var userRoles = await _userManager.GetRolesAsync(dbUser);
                        // получаем все роли
                        var allRoles = _roleManager.Roles.ToList();
                        // получаем список ролей, которые были добавлены
                        var addedRoles = roles.Except(userRoles);
                        // получаем роли, которые были удалены
                        var removedRoles = userRoles.Except(roles);

                        await _userManager.AddToRolesAsync(dbUser, addedRoles);

                        await _userManager.RemoveFromRolesAsync(dbUser, removedRoles);

                        return RedirectToAction("Index");
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.Id))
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
            return View(user);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(Guid id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}
