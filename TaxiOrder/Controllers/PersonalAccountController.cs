using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaxiOrder.Data;
using TaxiOrder.Models;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TaxiOrder.Controllers
{
    [Authorize]
    public class PersonalAccountController : BaseController
    {
        private readonly ApplicationContext _context;
        private readonly UserManager<User> _userManager;

        public PersonalAccountController(ApplicationContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index([Bind("UserId")] Guid? UserId)
        {
            var currentUser = _context.Users.SingleOrDefault(p => p.Id == UserId);

            if(currentUser != null)
            {
                ViewData["UserId"] = currentUser.Id;
            }
            else
            {
                ViewData["UserId"] = "2376";
            }

            return View();
        }
    }
}
