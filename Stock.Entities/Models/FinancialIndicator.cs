using System;
using System.Collections.Generic;

namespace Stock.Entities.Models;

public partial class FinancialIndicator
{
    public int Id { get; set; }

    public int? StockId { get; set; }

    public int Year { get; set; }

    public int Quarter { get; set; }

    public decimal? Eps { get; set; }

    public decimal? Pe { get; set; }

    public decimal? Pb { get; set; }

    public decimal? Roe { get; set; }

    public decimal? NetProfitMargin { get; set; }

    public decimal? BookValue { get; set; }

    public virtual Stock? Stock { get; set; }
}
