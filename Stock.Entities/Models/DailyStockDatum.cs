using System;
using System.Collections.Generic;

namespace Stock.Entities.Models;

public partial class DailyStockDatum
{
    public long Id { get; set; }

    public int? StockId { get; set; }

    public DateOnly TradingDate { get; set; }

    public decimal? OpenPrice { get; set; }

    public decimal? ClosePrice { get; set; }

    public decimal? HighPrice { get; set; }

    public decimal? LowPrice { get; set; }

    public long? Volume { get; set; }

    public long? BigOrderVolume { get; set; }

    public int? BigOrderCount { get; set; }

    public long? NetBuyVolume { get; set; }

    public string? WhaleSignal { get; set; }

    public virtual Stock? Stock { get; set; }
}
