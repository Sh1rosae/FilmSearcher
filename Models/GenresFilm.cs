using System;
using System.Collections.Generic;

namespace FilmSearcher.Models;

public partial class GenresFilm
{
    public int GenreId { get; set; }

    public int FilmId { get; set; }

    public virtual Film Film { get; set; } = null!;

    public virtual Genre Genre { get; set; } = null!;
}
