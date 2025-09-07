namespace FilmSearcher.Models
{
    public partial class SelectionFilm
    {
        public int SelectionId { get; set; }
        public int FilmId { get; set; }

        public virtual Selection Selection { get; set; } = null!;
        public virtual Film Film { get; set; } = null!;
    }
}
