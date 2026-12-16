using System;
using System.Collections.Generic;

namespace FimlsActorsEF.Models;

public partial class Movie
{
    public int MovieId { get; set; }

    public string? MovieTitle { get; set; }

    public virtual ICollection<Actor> Actors { get; set; } = new List<Actor>();
}
