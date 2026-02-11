-- Extension này cần thiết để sử dụng gen_random_uuid() trong PostgreSQL cũ hơn hoặc uuid_generate_v4()
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
-- Hoặc nếu dùng Postgres 13+ thì gen_random_uuid() tích hợp sẵn không cần extension, nhưng cứ enable cái này cho chắc.

-- Xóa các bảng cũ nếu tồn tại (để chạy lại từ đầu)
DROP TABLE IF EXISTS notifications CASCADE;
DROP TABLE IF EXISTS watchlists CASCADE;
DROP TABLE IF EXISTS news CASCADE;
DROP TABLE IF EXISTS stock_events CASCADE;
DROP TABLE IF EXISTS valuations CASCADE;
DROP TABLE IF EXISTS financial_indicators CASCADE;
DROP TABLE IF EXISTS daily_stock_data CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS stocks CASCADE;

-- Tạo bảng Stocks (Vẫn giữ ID serial vì mã chứng khoán thường ít nhạy cảm và cần gọn gàng)
CREATE TABLE stocks (
    id SERIAL PRIMARY KEY,
    symbol VARCHAR(10) UNIQUE NOT NULL,
    company_name TEXT NOT NULL,
    exchange VARCHAR(10),
    industry VARCHAR(100),
    state_ownership_percent DECIMAL(5, 2),
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT NOW()
);
CREATE INDEX idx_stocks_symbol ON stocks(symbol);

-- Tạo bảng Users: Đổi ID sang UUID
CREATE TABLE users (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(), -- Dùng UUID tự sinh ngẫu nhiên
    username VARCHAR(50) UNIQUE NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    password_hash TEXT NOT NULL,
    role VARCHAR(20) DEFAULT 'USER',
    fcm_token TEXT,
    is_premium BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMP DEFAULT NOW()
);
-- Index User không đổi

-- Dữ liệu thị trường & Cá mập
CREATE TABLE daily_stock_data (
    id BIGSERIAL PRIMARY KEY,
    stock_id INT REFERENCES stocks(id) ON DELETE CASCADE,
    trading_date DATE NOT NULL,
    open_price DECIMAL(18, 2),
    close_price DECIMAL(18, 2),
    high_price DECIMAL(18, 2),
    low_price DECIMAL(18, 2),
    volume BIGINT,
    big_order_volume BIGINT DEFAULT 0,
    big_order_count INT DEFAULT 0,
    net_buy_volume BIGINT DEFAULT 0,
    whale_signal VARCHAR(50),
    UNIQUE(stock_id, trading_date)
);
CREATE INDEX idx_daily_data_date ON daily_stock_data(trading_date);

-- Chỉ số tài chính
CREATE TABLE financial_indicators (
    id SERIAL PRIMARY KEY,
    stock_id INT REFERENCES stocks(id) ON DELETE CASCADE,
    year INT NOT NULL,
    quarter INT NOT NULL,
    eps DECIMAL(18, 2),
    pe DECIMAL(18, 2),
    pb DECIMAL(18, 2),
    roe DECIMAL(18, 2),
    net_profit_margin DECIMAL(18, 2),
    book_value DECIMAL(18, 2),
    UNIQUE(stock_id, year, quarter)
);

-- Định giá
CREATE TABLE valuations (
    id SERIAL PRIMARY KEY,
    stock_id INT REFERENCES stocks(id),
    method VARCHAR(50),
    fair_value DECIMAL(18, 2),
    current_price DECIMAL(18, 2),
    upside_percent DECIMAL(5, 2),
    recommendation VARCHAR(20),
    calculated_at TIMESTAMP DEFAULT NOW()
);

-- Game chứng khoán & Tin tức
CREATE TABLE stock_events (
    id SERIAL PRIMARY KEY,
    stock_id INT REFERENCES stocks(id),
    event_type VARCHAR(50),
    title TEXT NOT NULL,
    content TEXT,
    event_date DATE,
    impact_level VARCHAR(20),
    is_official BOOLEAN DEFAULT FALSE,
    source_url TEXT
);

CREATE TABLE news (
    id SERIAL PRIMARY KEY,
    stock_id INT REFERENCES stocks(id),
    title TEXT NOT NULL,
    summary TEXT,
    content TEXT,
    publish_date TIMESTAMP,
    sentiment_score DECIMAL(3, 2),
    raw_data JSONB,
    source VARCHAR(100)
);

-- Tương tác người dùng: Cập nhật tham chiếu tới User ID là UUID
CREATE TABLE watchlists (
    id SERIAL PRIMARY KEY,
    user_id UUID REFERENCES users(id) ON DELETE CASCADE, -- Đổi user_id sang UUID
    stock_id INT REFERENCES stocks(id) ON DELETE CASCADE,
    target_price DECIMAL(18, 2),
    added_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(user_id, stock_id)
);

CREATE TABLE notifications (
    id SERIAL PRIMARY KEY,
    user_id UUID REFERENCES users(id) ON DELETE CASCADE, -- Đổi user_id sang UUID
    title TEXT,
    body TEXT,
    is_read BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMP DEFAULT NOW()
);

CREATE INDEX idx_daily_stock_id_date ON daily_stock_data (stock_id, trading_date DESC);
CREATE INDEX idx_news_stock_publish ON news (stock_id, publish_date DESC);
CREATE INDEX idx_events_stock_date ON stock_events (stock_id, event_date DESC);
CREATE INDEX idx_watchlist_user_stock ON watchlists (user_id, stock_id);
-- CREATE INDEX idx_news_content_search ON news USING gin(to_tsvector('english', content)); -- Tạm comment cái này để tránh lỗi nếu chưa cài extension tìm kiếm
