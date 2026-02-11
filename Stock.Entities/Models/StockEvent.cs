using System;
using System.Collections.Generic;

namespace Stock.Entities.Models;

public partial class StockEvent
{
    public int Id { get; set; }

    public int? StockId { get; set; }

    public string? EventType { get; set; }

    public string Title { get; set; } = null!;

    public string? Content { get; set; }

    public DateOnly? EventDate { get; set; }

    public string? ImpactLevel { get; set; }

    public bool? IsOfficial { get; set; }

    public string? SourceUrl { get; set; }

    public virtual Stock? Stock { get; set; }
}
