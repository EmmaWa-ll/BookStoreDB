using System;
using System.Collections.Generic;

namespace BookStoreDB.Models;

public partial class Store
{
    public int StoreId { get; set; }

    public string? StoreName { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public virtual ICollection<StoreStock> StoreStocks { get; set; } = new List<StoreStock>();
}
