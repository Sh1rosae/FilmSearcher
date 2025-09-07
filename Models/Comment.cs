using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FilmSearcher.Models;

public partial class Comment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int FilmId { get; set; }

    public string Text { get; set; } = null!;

    public virtual Film Film { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
