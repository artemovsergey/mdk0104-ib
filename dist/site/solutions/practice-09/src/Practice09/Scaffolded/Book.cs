using System;
using System.Collections.Generic;

namespace Practice09.Scaffolded;

public partial class Book
{
    public int BookId { get; set; }

    public int AuthorId { get; set; }

    public string Title { get; set; } = null!;

    public int PublishedYear { get; set; }

    public virtual Author Author { get; set; } = null!;
}
