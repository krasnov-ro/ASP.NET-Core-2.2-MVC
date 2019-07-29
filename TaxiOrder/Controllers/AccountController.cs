using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TaxiOrder.Models;
using TaxiOrder.ViewModels;

namespace TaxiOrder.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        protected readonly ILogger<AccountController> _logger;

        const string defaultDomain = "asoft";
        const string defaultDomainSuffix = "@asoft.local";

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, ILogger<AccountController> logger = null)
        {
            _userManager = userManager;
            _signInManager = signInManager;

            if (null != logger)
            {
                _logger = logger;
            }
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginView model)
        {
            if (ModelState.IsValid)
            {
                var login = ExtractLogin(model.UserName);

                var access = LdapAuthenticating(login, model.Password);

                _logger.LogWarning($"Login: {login}, LdapAuthenticating: {access}");

                if (access)
                {
                    var userSearch = await _userManager.FindByNameAsync(login);

                    _logger.LogWarning($"userSearch: {userSearch}");

                    if (userSearch != null)
                    {
                        await _signInManager.SignInAsync(userSearch, false);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Такого пользователя не существует.");
                        return View();
                    }
                    _logger.LogWarning($"Login: {login}, userSearch: {userSearch}, LdapAuthenticating: {access}");
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Неправильный логин или пароль.");
                    return View();
                }
            }
            return View(model);
        }

        private bool LdapAuthenticating(string login, string password)
        {
            // временно для того чтобы не банил
            return true;
            try
            {
                string host = @"LDAP://asoft.local:389";

                DirectoryEntry root = new DirectoryEntry(
                    host, login, password,
                    AuthenticationTypes.None);

                object connected = root.NativeObject;
                if (connected != null)
                {
                    root.Close();
                    root.Dispose();
                    return true;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "denides");
            }
            return false;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOff()
        {
            // удаляем аутентификационные куки
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        private string ExtractLogin(string userName)
        {
            string login = "";

            int type1 = userName.IndexOf("@");
            int type2 = userName.IndexOf("/");

            if (type1 > -1)
            {
                string userDomain = userName.Remove(0, type1);
                var equals = string.Equals(userDomain, defaultDomainSuffix, StringComparison.OrdinalIgnoreCase);
                if (equals)
                    login = userName;


            }
            else if (type2 > -1)
            {
                string userDomain = userName.Remove(type2, userName.Length - type2);
                var equals = string.Equals(userDomain, defaultDomain, StringComparison.OrdinalIgnoreCase);
                if (equals)
                {
                    userName = userName.Remove(0, type2 + 1);
                    login = string.Concat(userName, defaultDomainSuffix);
                }

            }
            else
            {
                login = string.Concat(userName, defaultDomainSuffix);
            }

            return login;

        }
    }

}