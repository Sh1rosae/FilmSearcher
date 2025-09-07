using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilmSearcher.Models;
using System.Security.Claims;

namespace FilmSearcher.Controllers
{
    public class FilmController : Controller
    {
        private readonly FilmSearcherSiteContext _context;

        public FilmController(FilmSearcherSiteContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Details(int id)
        {
            var film = await _context.Films
                .Include(f => f.Comments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (film == null)
                return NotFound();

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
                if (user != null)
                {
                    var selections = await _context.Selections
                        .Where(s => s.UserId == user.Id)
                        .ToListAsync();
                    ViewBag.Selections = selections;
                }
            }

            return View(film);
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(int filmId, string text)
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
                return Unauthorized();

            var comment = new Comment
            {
                FilmId = filmId,
                UserId = user.Id,
                Text = text
            };
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = filmId });
        }

        [HttpPost]
        public async Task<IActionResult> AddToSelection(int filmId, int selectionId)
        {
            if (!_context.SelectionFilms.Any(sf => sf.FilmId == filmId && sf.SelectionId == selectionId))
            {
                var selectionFilm = new SelectionFilm
                {
                    FilmId = filmId,
                    SelectionId = selectionId
                };

                _context.SelectionFilms.Add(selectionFilm);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Details", new { id = filmId });
        }

        public async Task<IActionResult> EditComment(int id)
        {
            var comment = await _context.Comments.Include(c => c.User)
                                                 .FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null)
                return NotFound();

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (currentUser == null || comment.UserId != currentUser.Id)
                return Unauthorized();

            return View(comment); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditComment(int id, string text)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null)
                return NotFound();

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (currentUser == null || comment.UserId != currentUser.Id)
                return Unauthorized();

            comment.Text = text;
            _context.Comments.Update(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = comment.FilmId });
        }


        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null)
                return NotFound();

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (currentUser == null || comment.UserId != currentUser.Id)
                return Unauthorized();

            return View(comment); 
                                  
        }

        [HttpPost, ActionName("DeleteComment")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCommentConfirmed(int id)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null)
                return NotFound();

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (currentUser == null || comment.UserId != currentUser.Id)
                return Unauthorized();

            int filmId = comment.FilmId;

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = filmId });
        }
    }
}
