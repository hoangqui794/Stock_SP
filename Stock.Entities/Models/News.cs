using System;
using System.Collections.Generic;

namespace Stock.Entities.Models;

public partial class News
{
    public int Id { get; set; }

    public int? StockId { get; set; }

    public string Title { get; set; } = null!;

    public string? Summary { get; set; }

    public string? Content { get; set; }

    public DateTime? PublishDate { get; set; }

    public decimal? SentimentScore { get; set; }

    public string? RawData { get; set; }

    public string? Source { get; set; }

    public virtual Stock? Stock { get; set; }
}
