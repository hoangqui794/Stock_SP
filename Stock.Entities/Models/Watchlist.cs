using System;
using System.Collections.Generic;

namespace Stock.Entities.Models;

public partial class Watchlist
{
    public int Id { get; set; }

    public Guid? UserId { get; set; }

    public int? StockId { get; set; }

    public decimal? TargetPrice { get; set; }

    public DateTime? AddedAt { get; set; }

    public virtual Stock? Stock { get; set; }

    public virtual User? User { get; set; }
}
