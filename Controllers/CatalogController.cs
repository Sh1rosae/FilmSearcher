using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilmSearcher.Models;
using System.Linq;
using System.Threading.Tasks;

namespace FilmSearcher.Controllers
{
    public class CatalogController : Controller
    {
        private readonly FilmSearcherSiteContext _context;

        public CatalogController(FilmSearcherSiteContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? keyword,
            string? releaseYear,
            string? minRating,
            string? genres,
            string? partial)
        {
            var filmsQuery = _context.Films.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                filmsQuery = filmsQuery.Where(f => f.Name.Contains(keyword));
            }

            if (!string.IsNullOrEmpty(releaseYear))
            {
                var parts = releaseYear.Split('-');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int startYear) &&
                    int.TryParse(parts[1], out int endYear))
                {
                    filmsQuery = filmsQuery.Where(f => f.YearOfRelease.Year >= startYear && f.YearOfRelease.Year <= endYear);
                }
            }

            if (!string.IsNullOrEmpty(minRating) && double.TryParse(minRating, out double rating))
            {
                filmsQuery = filmsQuery.Where(f => f.OverallRating >= rating);
            }

            if (!string.IsNullOrEmpty(genres))
            {
                var genreList = genres.Split(',')
                                      .Select(x => x.Trim())
                                      .Where(x => !string.IsNullOrEmpty(x))
                                      .ToList();
                if (genreList.Any())
                {
                    filmsQuery = filmsQuery.Where(f =>
                        genreList.All(selectedGenre =>
                            _context.GenresFilms.Any(gf => gf.FilmId == f.Id && gf.Genre.Name == selectedGenre)));
                }
            }

            var films = await filmsQuery.ToListAsync();

            if (partial == "true")
            {
                return PartialView("_FilmCardsPartial", films);
            }
            return View(films);
        }
    }
}
