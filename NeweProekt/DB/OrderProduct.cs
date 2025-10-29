using System;
using System.Collections.Generic;

namespace NeweProekt.DB;

public partial class OrderProduct
{
    public int IdProduct { get; set; }

    public int IdOrder { get; set; }

    public int Count { get; set; }

    public virtual Order IdOrderNavigation { get; set; } = null!;

    public virtual Good IdProductNavigation { get; set; } = null!;
}
