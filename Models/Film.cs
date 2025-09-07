using System;
using System.Collections.Generic;

namespace FilmSearcher.Models;

public partial class Film
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public double OverallRating { get; set; }

    public DateOnly YearOfRelease { get; set; }

    public string Description { get; set; } = null!;

    public byte[]? Image { get; set; }
    public virtual ICollection<SelectionFilm> SelectionFilms { get; set; } = new List<SelectionFilm>();
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
