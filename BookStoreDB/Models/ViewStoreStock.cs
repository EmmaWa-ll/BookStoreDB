using System;
using System.Collections.Generic;

namespace BookStoreDB.Models;

public partial class ViewStoreStock
{
    public string? StoreName { get; set; }

    public string? City { get; set; }

    public string? Title { get; set; }

    public string Isbn13 { get; set; } = null!;

    public int? Quantity { get; set; }
}
