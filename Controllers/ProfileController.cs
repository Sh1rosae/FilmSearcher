using Microsoft.AspNetCore.Mvc;
using FilmSearcher.Models;
using FilmSearcher.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authentication;

namespace FilmSearcher.Controllers
{
    public class ProfileController : Controller
    {
        private readonly FilmSearcherSiteContext _context;
        private readonly EmailService _emailService;
        public ProfileController(FilmSearcherSiteContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }
        [HttpGet]
        public async Task<IActionResult> Account()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            var recommendedMovies = await _context.Films
                .Where(f => f.YearOfRelease >= new DateOnly(2000, 1, 1)
                         && f.OverallRating >= 8.0
                         && f.OverallRating <= 10)
                .ToListAsync();
            ViewBag.RecommendedMovies = recommendedMovies;
            return View(user);
        }
        [HttpGet]
        public async Task<IActionResult> GetAvatar(int? uid, string dummy)
        {
            User? user = null;
            if (uid.HasValue)
                user = await _context.Users.FirstOrDefaultAsync(u => u.Id == uid.Value);
            else
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            }
            if (user?.Image != null)
                return File(user.Image, "image/jpeg");
            string defaultPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "profile-picture.png");
            return PhysicalFile(defaultPath, "image/png");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateAvatar(IFormFile avatarFile)
        {
            if (avatarFile != null && avatarFile.Length > 0)
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
                if (user != null)
                {
                    using (var ms = new MemoryStream())
                    {
                        await avatarFile.CopyToAsync(ms);
                        user.Image = ms.ToArray();
                    }
                    _context.Users.Update(user);
                    await _context.SaveChangesAsync();
                }
            }
            return RedirectToAction("Account");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            string currentPassword,
            string newPassword,
            string confirmNewPassword)
        {
            if (string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmNewPassword))
            {
                return BadRequest(new { errors = new[] { "Заполните все поля." } });
            }

            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(currentPassword, user.Password))
            {
                return BadRequest(new { errors = new[] { "Неверный текущий пароль." } });
            }

            if (newPassword != confirmNewPassword)
            {
                return BadRequest(new { errors = new[] { "Новый пароль и подтверждение не совпадают." } });
            }
                
            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Json(new { message = "Пароль успешно изменён." });
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeEmail(string newEmail)
        {
            var currentEmail = User.FindFirstValue(ClaimTypes.Email);
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == currentEmail);
            if (currentUser == null)
                return RedirectToAction("Account");
            if (await _context.Users.AnyAsync(u => u.Email == newEmail && u.Id != currentUser.Id))
                return BadRequest(new { errors = new[] { "Данный email уже используется другим аккаунтом." } });
            if (newEmail == currentUser.Email)
                return BadRequest(new { errors = new[] { "Новый email совпадает с текущим." } });
            var code = new Random().Next(100000, 999999).ToString();
            TempData["EmailTwoFactorCode"] = code;
            TempData["NewEmail"] = newEmail;
            await _emailService.SendTwoFactorCodeAsync(newEmail, code);
            return Json(new { success = true });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmEmailChange(string confirmationCode)
        {
            var savedCode = TempData["EmailTwoFactorCode"]?.ToString();
            var newEmail = TempData["NewEmail"]?.ToString();
            if (string.IsNullOrEmpty(savedCode) || string.IsNullOrEmpty(newEmail))
                return BadRequest(new { errors = new[] { "Время подтверждения истекло или произошла ошибка. Попробуйте снова." } });

            if (confirmationCode == savedCode)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id.ToString() == userId);
                if (user != null)
                {
                    user.Email = newEmail;
                    _context.Users.Update(user);
                    await _context.SaveChangesAsync();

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

                    return Json(new { success = true });
                }
                else
                {
                    return BadRequest(new { errors = new[] { "Пользователь не найден." } });
                }
            }
            else
            {
                TempData["EmailTwoFactorCode"] = savedCode;
                TempData["NewEmail"] = newEmail;
                return BadRequest(new { errors = new[] { "Неверный код подтверждения." } });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
            {
                TempData["ErrorMessage"] = "Введите новое имя.";
                return RedirectToAction("Account");
            }
            var currentEmail = User.FindFirstValue(ClaimTypes.Email);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == currentEmail);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Пользователь не найден.";
                return RedirectToAction("Account");
            }
            user.Username = newName;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Имя успешно изменено.";
            return RedirectToAction("Account");
        }
        [HttpGet]
        public async Task<IActionResult> Selection()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return RedirectToAction("Login", "Auth");
            var selections = await _context.Selections
                .Where(s => s.UserId == user.Id)
                .Include(s => s.SelectionFilms).ThenInclude(sf => sf.Film)
                .ToListAsync();
            return View(selections);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSelection([FromForm] string name)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return Unauthorized();
            }

            bool selectionExists = await _context.Selections
                .AnyAsync(s => s.UserId == user.Id && s.Name.ToLower() == name.ToLower());
            if (selectionExists)
            {
                return BadRequest("Подборка с таким именем уже существует.");
            }

            var selection = new Selection { UserId = user.Id, Name = name };
            _context.Selections.Add(selection);
            await _context.SaveChangesAsync();
            return Json(new { id = selection.Id, name = selection.Name });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSelection(int id)
        {
            var selection = await _context.Selections.FindAsync(id);
            if (selection != null)
            {
                _context.Selections.Remove(selection);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Selection");
        }
    }
}
