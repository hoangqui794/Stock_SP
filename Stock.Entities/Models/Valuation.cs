using System;
using System.Collections.Generic;

namespace Stock.Entities.Models;

public partial class Valuation
{
    public int Id { get; set; }

    public int? StockId { get; set; }

    public string? Method { get; set; }

    public decimal? FairValue { get; set; }

    public decimal? CurrentPrice { get; set; }

    public decimal? UpsidePercent { get; set; }

    public string? Recommendation { get; set; }

    public DateTime? CalculatedAt { get; set; }

    public virtual Stock? Stock { get; set; }
}
