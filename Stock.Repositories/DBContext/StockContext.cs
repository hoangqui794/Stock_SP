using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Stock.Entities.Models;

//namespace Stock.Entities.Models;
namespace Stock.Repositories.DBContext;

public partial class StockContext : DbContext
{
    public StockContext()
    {
    }

    public StockContext(DbContextOptions<StockContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DailyStockDatum> DailyStockData { get; set; }

    public virtual DbSet<FinancialIndicator> FinancialIndicators { get; set; }

    public virtual DbSet<News> News { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Stock.Entities.Models.Stock> Stocks { get; set; }

    public virtual DbSet<StockEvent> StockEvents { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Valuation> Valuations { get; set; }

    public virtual DbSet<Watchlist> Watchlists { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=stock;Username=postgres;Password=a");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DailyStockDatum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("daily_stock_data_pkey");

            entity.ToTable("daily_stock_data");

            entity.HasIndex(e => new { e.StockId, e.TradingDate }, "daily_stock_data_stock_id_trading_date_key").IsUnique();

            entity.HasIndex(e => e.TradingDate, "idx_daily_data_date");

            entity.HasIndex(e => new { e.StockId, e.TradingDate }, "idx_daily_stock_id_date").IsDescending(false, true);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BigOrderCount)
                .HasDefaultValue(0)
                .HasColumnName("big_order_count");
            entity.Property(e => e.BigOrderVolume)
                .HasDefaultValue(0L)
                .HasColumnName("big_order_volume");
            entity.Property(e => e.ClosePrice)
                .HasPrecision(18, 2)
                .HasColumnName("close_price");
            entity.Property(e => e.HighPrice)
                .HasPrecision(18, 2)
                .HasColumnName("high_price");
            entity.Property(e => e.LowPrice)
                .HasPrecision(18, 2)
                .HasColumnName("low_price");
            entity.Property(e => e.NetBuyVolume)
                .HasDefaultValue(0L)
                .HasColumnName("net_buy_volume");
            entity.Property(e => e.OpenPrice)
                .HasPrecision(18, 2)
                .HasColumnName("open_price");
            entity.Property(e => e.StockId).HasColumnName("stock_id");
            entity.Property(e => e.TradingDate).HasColumnName("trading_date");
            entity.Property(e => e.Volume).HasColumnName("volume");
            entity.Property(e => e.WhaleSignal)
                .HasMaxLength(50)
                .HasColumnName("whale_signal");

            entity.HasOne(d => d.Stock).WithMany(p => p.DailyStockData)
                .HasForeignKey(d => d.StockId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("daily_stock_data_stock_id_fkey");
        });

        modelBuilder.Entity<FinancialIndicator>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("financial_indicators_pkey");

            entity.ToTable("financial_indicators");

            entity.HasIndex(e => new { e.StockId, e.Year, e.Quarter }, "financial_indicators_stock_id_year_quarter_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BookValue)
                .HasPrecision(18, 2)
                .HasColumnName("book_value");
            entity.Property(e => e.Eps)
                .HasPrecision(18, 2)
                .HasColumnName("eps");
            entity.Property(e => e.NetProfitMargin)
                .HasPrecision(18, 2)
                .HasColumnName("net_profit_margin");
            entity.Property(e => e.Pb)
                .HasPrecision(18, 2)
                .HasColumnName("pb");
            entity.Property(e => e.Pe)
                .HasPrecision(18, 2)
                .HasColumnName("pe");
            entity.Property(e => e.Quarter).HasColumnName("quarter");
            entity.Property(e => e.Roe)
                .HasPrecision(18, 2)
                .HasColumnName("roe");
            entity.Property(e => e.StockId).HasColumnName("stock_id");
            entity.Property(e => e.Year).HasColumnName("year");

            entity.HasOne(d => d.Stock).WithMany(p => p.FinancialIndicators)
                .HasForeignKey(d => d.StockId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("financial_indicators_stock_id_fkey");
        });

        modelBuilder.Entity<News>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("news_pkey");

            entity.ToTable("news");

            entity.HasIndex(e => new { e.StockId, e.PublishDate }, "idx_news_stock_publish").IsDescending(false, true);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.PublishDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("publish_date");
            entity.Property(e => e.RawData)
                .HasColumnType("jsonb")
                .HasColumnName("raw_data");
            entity.Property(e => e.SentimentScore)
                .HasPrecision(3, 2)
                .HasColumnName("sentiment_score");
            entity.Property(e => e.Source)
                .HasMaxLength(100)
                .HasColumnName("source");
            entity.Property(e => e.StockId).HasColumnName("stock_id");
            entity.Property(e => e.Summary).HasColumnName("summary");
            entity.Property(e => e.Title).HasColumnName("title");

            entity.HasOne(d => d.Stock).WithMany(p => p.News)
                .HasForeignKey(d => d.StockId)
                .HasConstraintName("news_stock_id_fkey");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notifications_pkey");

            entity.ToTable("notifications");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.IsRead)
                .HasDefaultValue(false)
                .HasColumnName("is_read");
            entity.Property(e => e.Title).HasColumnName("title");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("notifications_user_id_fkey");
        });

        modelBuilder.Entity<Stock.Entities.Models.Stock>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stocks_pkey");

            entity.ToTable("stocks");

            entity.HasIndex(e => e.Symbol, "idx_stocks_symbol");

            entity.HasIndex(e => e.Symbol, "stocks_symbol_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyName).HasColumnName("company_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Exchange)
                .HasMaxLength(10)
                .HasColumnName("exchange");
            entity.Property(e => e.Industry)
                .HasMaxLength(100)
                .HasColumnName("industry");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.StateOwnershipPercent)
                .HasPrecision(5, 2)
                .HasColumnName("state_ownership_percent");
            entity.Property(e => e.Symbol)
                .HasMaxLength(10)
                .HasColumnName("symbol");
        });

        modelBuilder.Entity<StockEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stock_events_pkey");

            entity.ToTable("stock_events");

            entity.HasIndex(e => new { e.StockId, e.EventDate }, "idx_events_stock_date").IsDescending(false, true);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.EventDate).HasColumnName("event_date");
            entity.Property(e => e.EventType)
                .HasMaxLength(50)
                .HasColumnName("event_type");
            entity.Property(e => e.ImpactLevel)
                .HasMaxLength(20)
                .HasColumnName("impact_level");
            entity.Property(e => e.IsOfficial)
                .HasDefaultValue(false)
                .HasColumnName("is_official");
            entity.Property(e => e.SourceUrl).HasColumnName("source_url");
            entity.Property(e => e.StockId).HasColumnName("stock_id");
            entity.Property(e => e.Title).HasColumnName("title");

            entity.HasOne(d => d.Stock).WithMany(p => p.StockEvents)
                .HasForeignKey(d => d.StockId)
                .HasConstraintName("stock_events_stock_id_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.HasIndex(e => e.Username, "users_username_key").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.FcmToken).HasColumnName("fcm_token");
            entity.Property(e => e.IsPremium)
                .HasDefaultValue(false)
                .HasColumnName("is_premium");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValueSql("'USER'::character varying")
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");
        });

        modelBuilder.Entity<Valuation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("valuations_pkey");

            entity.ToTable("valuations");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CalculatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("calculated_at");
            entity.Property(e => e.CurrentPrice)
                .HasPrecision(18, 2)
                .HasColumnName("current_price");
            entity.Property(e => e.FairValue)
                .HasPrecision(18, 2)
                .HasColumnName("fair_value");
            entity.Property(e => e.Method)
                .HasMaxLength(50)
                .HasColumnName("method");
            entity.Property(e => e.Recommendation)
                .HasMaxLength(20)
                .HasColumnName("recommendation");
            entity.Property(e => e.StockId).HasColumnName("stock_id");
            entity.Property(e => e.UpsidePercent)
                .HasPrecision(5, 2)
                .HasColumnName("upside_percent");

            entity.HasOne(d => d.Stock).WithMany(p => p.Valuations)
                .HasForeignKey(d => d.StockId)
                .HasConstraintName("valuations_stock_id_fkey");
        });

        modelBuilder.Entity<Watchlist>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("watchlists_pkey");

            entity.ToTable("watchlists");

            entity.HasIndex(e => new { e.UserId, e.StockId }, "idx_watchlist_user_stock");

            entity.HasIndex(e => new { e.UserId, e.StockId }, "watchlists_user_id_stock_id_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AddedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("added_at");
            entity.Property(e => e.StockId).HasColumnName("stock_id");
            entity.Property(e => e.TargetPrice)
                .HasPrecision(18, 2)
                .HasColumnName("target_price");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Stock).WithMany(p => p.Watchlists)
                .HasForeignKey(d => d.StockId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("watchlists_stock_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Watchlists)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("watchlists_user_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}