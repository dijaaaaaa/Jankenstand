using System;
using System.Collections.Generic;

namespace FimlsActorsEF.Models;

public partial class Actor
{
    public int ActorId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
