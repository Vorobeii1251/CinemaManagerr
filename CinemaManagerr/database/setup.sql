CREATE DATABASE CinemaDB;
GO
USE CinemaDB;
GO

-- 1. Залы
CREATE TABLE halls (
    id INT PRIMARY KEY IDENTITY(1,1),
    name NVARCHAR(50) NOT NULL,
    total_seats INT NOT NULL CHECK (total_seats > 0)
);

-- 2. Фильмы
CREATE TABLE movies (
    id INT PRIMARY KEY IDENTITY(1,1),
    title NVARCHAR(200) NOT NULL,
    duration_minutes INT NOT NULL CHECK (duration_minutes > 0)
);

-- 3. Клиенты
CREATE TABLE customers (
    id INT PRIMARY KEY IDENTITY(1,1),
    full_name NVARCHAR(150) NOT NULL,
    phone NVARCHAR(20) NOT NULL
);

-- 4. Сеансы
CREATE TABLE screenings (
    id INT PRIMARY KEY IDENTITY(1,1),
    movie_id INT NOT NULL FOREIGN KEY REFERENCES movies(id),
    hall_id INT NOT NULL FOREIGN KEY REFERENCES halls(id),
    start_time DATETIME NOT NULL,
    base_price DECIMAL(10,2) NOT NULL CHECK (base_price >= 0),
    is_cancelled BIT DEFAULT 0
);

-- 5. Места (физическая схема зала)
CREATE TABLE seats (
    id INT PRIMARY KEY IDENTITY(1,1),
    hall_id INT NOT NULL FOREIGN KEY REFERENCES halls(id),
    row_number INT NOT NULL,
    seat_number INT NOT NULL,
    CONSTRAINT UQ_Hall_Seat UNIQUE (hall_id, row_number, seat_number)
);

-- 6. Билеты
CREATE TABLE tickets (
    id INT PRIMARY KEY IDENTITY(1,1),
    screening_id INT NOT NULL FOREIGN KEY REFERENCES screenings(id),
    seat_id INT NOT NULL FOREIGN KEY REFERENCES seats(id),
    customer_id INT NOT NULL FOREIGN KEY REFERENCES customers(id),
    final_price DECIMAL(10,2) NOT NULL,
    purchase_time DATETIME DEFAULT GETDATE(),
    -- Бизнес-правило: одно место на сеанс продается один раз
    CONSTRAINT UQ_Screening_Seat UNIQUE (screening_id, seat_id) 
);
GO

-- Тестовые данные (seed)
INSERT INTO halls (name, total_seats) VALUES (N'Красный', 20), (N'Синий', 15);
INSERT INTO movies (title, duration_minutes) VALUES (N'Терминатор', 120), (N'Мстители', 140);
INSERT INTO customers (full_name, phone) VALUES (N'Иванов И.И.', N'+79990000001'), (N'Петров П.П.', N'+79990000002');
INSERT INTO screenings (movie_id, hall_id, start_time, base_price) VALUES 
(1, 1, '2026-11-20 18:00:00', 500.00), 
(2, 2, '2026-11-20 20:00:00', 600.00);

-- Заполняем места для Красного зала (2 ряда по 10 мест)
INSERT INTO seats (hall_id, row_number, seat_number) 
SELECT 1, 1, number FROM master..spt_values WHERE type='P' AND number BETWEEN 1 AND 10;
INSERT INTO seats (hall_id, row_number, seat_number) 
SELECT 1, 2, number FROM master..spt_values WHERE type='P' AND number BETWEEN 1 AND 10;
GO