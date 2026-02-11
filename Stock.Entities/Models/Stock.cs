using System;
using System.Collections.Generic;

namespace Stock.Entities.Models;

public partial class Stock
{
    public int Id { get; set; }

    public string Symbol { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public string? Exchange { get; set; }

    public string? Industry { get; set; }

    public decimal? StateOwnershipPercent { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<DailyStockDatum> DailyStockData { get; set; } = new List<DailyStockDatum>();

    public virtual ICollection<FinancialIndicator> FinancialIndicators { get; set; } = new List<FinancialIndicator>();

    public virtual ICollection<News> News { get; set; } = new List<News>();

    public virtual ICollection<StockEvent> StockEvents { get; set; } = new List<StockEvent>();

    public virtual ICollection<Valuation> Valuations { get; set; } = new List<Valuation>();

    public virtual ICollection<Watchlist> Watchlists { get; set; } = new List<Watchlist>();
}
