using System;
using System.Collections.Generic;

namespace NeweProekt.DB;

public partial class Good
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Price { get; set; } = null!;
}
