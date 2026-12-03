using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CinemaManager.Data
{
    public class DbHelper
    {
        private readonly string _connString = "Server=localhost;Database=CinemaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public DataTable GetScreenings()
        {
            using var conn = new SqlConnection(_connString);
            string sql = @"
                SELECT s.id, m.title AS Movie, h.name AS Hall, s.start_time, s.base_price, s.is_cancelled
                FROM screenings s
                JOIN movies m ON s.movie_id = m.id
                JOIN halls h ON s.hall_id = h.id
                ORDER BY s.start_time";
            using var cmd = new SqlCommand(sql, conn);
            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public DataTable GetSeats(int screeningId)
        {
            using var conn = new SqlConnection(_connString);
            // LEFT JOIN, чтобы видеть занятые места
            string sql = @"
                SELECT st.id, st.row_number, st.seat_number, 
                       CASE WHEN t.id IS NULL THEN 'Свободно' ELSE 'Занято' END AS status
                FROM seats st
                JOIN screenings s ON st.hall_id = s.hall_id
                LEFT JOIN tickets t ON t.seat_id = st.id AND t.screening_id = s.id
                WHERE s.id = @sid
                ORDER BY st.row_number, st.seat_number";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@sid", screeningId);
            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        // ТРАНЗАКЦИОННАЯ ОПЕРАЦИЯ (Продажа билета)
        public string SellTicket(int screeningId, int seatId, int customerId)
        {
            using var conn = new SqlConnection(_connString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                // 1. Проверка: не отменен ли сеанс
                using var checkScreeningCmd = new SqlCommand("SELECT is_cancelled FROM screenings WHERE id = @sid", conn, transaction);
                checkScreeningCmd.Parameters.AddWithValue("@sid", screeningId);
                bool isCancelled = (bool)checkScreeningCmd.ExecuteScalar();
                if (isCancelled) throw new Exception("Сеанс отменен.");

                // 2. Проверка: свободно ли место
                using var checkSeatCmd = new SqlCommand("SELECT COUNT(*) FROM tickets WHERE screening_id = @sid AND seat_id = @seat", conn, transaction);
                checkSeatCmd.Parameters.AddWithValue("@sid", screeningId);
                checkSeatCmd.Parameters.AddWithValue("@seat", seatId);
                if ((int)checkSeatCmd.ExecuteScalar() > 0)
                    throw new Exception("Место уже занято!");

                // 3. Получаем цену сеанса
                using var priceCmd = new SqlCommand("SELECT base_price FROM screenings WHERE id = @sid", conn, transaction);
                priceCmd.Parameters.AddWithValue("@sid", screeningId);
                decimal price = (decimal)priceCmd.ExecuteScalar();

                // 4. Вставка билета
                using var insertCmd = new SqlCommand(
                    "INSERT INTO tickets (screening_id, seat_id, customer_id, final_price) VALUES (@sid, @seat, @cid, @price)",
                    conn, transaction);
                insertCmd.Parameters.AddWithValue("@sid", screeningId);
                insertCmd.Parameters.AddWithValue("@seat", seatId);
                insertCmd.Parameters.AddWithValue("@cid", customerId);
                insertCmd.Parameters.AddWithValue("@price", price);
                insertCmd.ExecuteNonQuery();

                transaction.Commit();
                return "Билет успешно оформлен!";
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return "Ошибка: " + ex.Message;
            }
        }

        // Отмена билета
        public void CancelTicket(int ticketId)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand("DELETE FROM tickets WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", ticketId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // Отчет: Заполняемость и выручка
        public DataTable GetReport()
        {
            using var conn = new SqlConnection(_connString);
            string sql = @"
                SELECT m.title AS Movie, h.name AS Hall, s.start_time,
                       h.total_seats AS TotalSeats,
                       COUNT(t.id) AS SoldTickets,
                       ISNULL(SUM(t.final_price), 0) AS Revenue
                FROM screenings s
                JOIN movies m ON s.movie_id = m.id
                JOIN halls h ON s.hall_id = h.id
                LEFT JOIN tickets t ON t.screening_id = s.id
                GROUP BY m.title, h.name, s.start_time, h.total_seats
                ORDER BY s.start_time";
            using var cmd = new SqlCommand(sql, conn);
            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }
}