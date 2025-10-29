using System;
using System.Collections.Generic;

namespace NeweProekt.DB;

public partial class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Street { get; set; } = null!;

    public string City { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string PaymentMethodId { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
