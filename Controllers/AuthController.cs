using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilmSearcher.Models;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.AspNetCore.Authorization;

namespace FilmSearcher.Controllers
{
    public class AuthController : Controller
    {
        private readonly FilmSearcherSiteContext _context;

        public AuthController(FilmSearcherSiteContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return PartialView("_LoginModal");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Введите email и пароль.");
                return new JsonResult(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors)
                                              .Select(e => e.ErrorMessage)
                })
                { StatusCode = 400 };
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                ModelState.AddModelError("", "Неверный email или пароль.");
                return new JsonResult(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors)
                                              .Select(e => e.ErrorMessage)
                })
                { StatusCode = 400 };
            }

            await SignInUser(user);
            return RedirectToAction("Index", "Catalog");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return PartialView("_RegisterModal");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string username, string email, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                ModelState.AddModelError("", "Введите все необходимые данные.");
                return new JsonResult(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors)
                                              .Select(e => e.ErrorMessage)
                })
                { StatusCode = 400 };
            }

            if (password.Length < 6)
            {
                ModelState.AddModelError("", "Пароль должен быть не менее 6 символов.");
                return new JsonResult(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors)
                                              .Select(e => e.ErrorMessage)
                })
                { StatusCode = 400 };
            }

            if (!password.Equals(confirmPassword))
            {
                ModelState.AddModelError("", "Пароли не совпадают.");
                return new JsonResult(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors)
                                              .Select(e => e.ErrorMessage)
                })
                { StatusCode = 400 };
            }

            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                ModelState.AddModelError("", "Пользователь с таким email уже существует.");
                return new JsonResult(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors)
                                              .Select(e => e.ErrorMessage)
                })
                { StatusCode = 400 };
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 4);

            var newUser = new User
            {
                Username = username,
                Email = email,
                Password = hashedPassword
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Аккаунт успешно создан, удачного поиска любимых фильмов!";

            await SignInUser(newUser);
            return RedirectToAction("Index", "Catalog");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        private async Task SignInUser(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(1)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
        }
    }
}
