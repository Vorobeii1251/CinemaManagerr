-- 1. сначало удаляю старую бд и создаю новую
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'CinemaDB')
BEGIN
    ALTER DATABASE CinemaDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CinemaDB;
END
GO

CREATE DATABASE CinemaDB;
GO

USE CinemaDB;
GO

-- Залы
CREATE TABLE halls (
    id INT PRIMARY KEY IDENTITY(1,1),
    name NVARCHAR(50) NOT NULL,
    total_seats INT NOT NULL CHECK (total_seats > 0)
);

-- Фильмы
CREATE TABLE movies (
    id INT PRIMARY KEY IDENTITY(1,1),
    title NVARCHAR(200) NOT NULL,
    duration_minutes INT NOT NULL CHECK (duration_minutes > 0)
);

-- Клиенты
CREATE TABLE customers (
    id INT PRIMARY KEY IDENTITY(1,1),
    full_name NVARCHAR(150) NOT NULL,
    phone NVARCHAR(20) NOT NULL
);

-- Сеансы
CREATE TABLE screenings (
    id INT PRIMARY KEY IDENTITY(1,1),
    movie_id INT NOT NULL FOREIGN KEY REFERENCES movies(id),
    hall_id INT NOT NULL FOREIGN KEY REFERENCES halls(id),
    start_time DATETIME NOT NULL,
    base_price DECIMAL(10,2) NOT NULL CHECK (base_price >= 0),
    is_cancelled BIT DEFAULT 0
);

-- Места
CREATE TABLE seats (
    id INT PRIMARY KEY IDENTITY(1,1),
    hall_id INT NOT NULL FOREIGN KEY REFERENCES halls(id),
    row_number INT NOT NULL,
    seat_number INT NOT NULL,
    CONSTRAINT UQ_Hall_Seat UNIQUE (hall_id, row_number, seat_number)
);

-- Билеты
CREATE TABLE tickets (
    id INT PRIMARY KEY IDENTITY(1,1),
    screening_id INT NOT NULL FOREIGN KEY REFERENCES screenings(id),
    seat_id INT NOT NULL FOREIGN KEY REFERENCES seats(id),
    customer_id INT NOT NULL FOREIGN KEY REFERENCES customers(id),
    final_price DECIMAL(10,2) NOT NULL,
    purchase_time DATETIME DEFAULT GETDATE(),
    CONSTRAINT UQ_Screening_Seat UNIQUE (screening_id, seat_id) 
);
GO

-- Залы
INSERT INTO halls (name, total_seats) VALUES (N'Красный', 20), (N'Синий', 15);

-- Фильмы
INSERT INTO movies (title, duration_minutes) VALUES (N'Терминатор', 120), (N'Мстители', 140);

-- Клиенты
INSERT INTO customers (full_name, phone) VALUES 
(N'Иванов И.И.', N'+79990000001'), 
(N'Петров П.П.', N'+79990000002'),
(N'Сидоров С.С.', N'+79990000003');

-- Сеансы 
INSERT INTO screenings (movie_id, hall_id, start_time, base_price) VALUES 
(1, 1, '20261120 18:00:00', 500.00), 
(2, 2, '20261120 20:00:00', 600.00);

-- Места для 1-го зала (Красный) - 2 ряда по 10 мест
INSERT INTO seats (hall_id, row_number, seat_number) 
SELECT 1, 1, number FROM master..spt_values WHERE type='P' AND number BETWEEN 1 AND 10;
INSERT INTO seats (hall_id, row_number, seat_number) 
SELECT 1, 2, number FROM master..spt_values WHERE type='P' AND number BETWEEN 1 AND 10;

-- Места для 2-го зала (Синий) - 2 ряда (10 и 5 мест)
INSERT INTO seats (hall_id, row_number, seat_number) 
SELECT 2, 1, number FROM master..spt_values WHERE type='P' AND number BETWEEN 1 AND 10;
INSERT INTO seats (hall_id, row_number, seat_number) 
SELECT 2, 2, number FROM master..spt_values WHERE type='P' AND number BETWEEN 1 AND 5;
GO

GO
