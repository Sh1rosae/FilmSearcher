using System.Collections.Generic;

namespace FilmSearcher.Models
{
    public partial class Selection
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = null!;

        public virtual User User { get; set; } = null!;
        public virtual ICollection<SelectionFilm> SelectionFilms { get; set; } = new List<SelectionFilm>();
    }
}
