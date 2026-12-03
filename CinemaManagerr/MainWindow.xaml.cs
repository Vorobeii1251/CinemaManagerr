using System;
using System.Windows;
using System.Windows.Controls;
using CinemaManager.Data;

namespace CinemaManager
{
    public partial class MainWindow : Window
    {
        private readonly DbHelper _db = new();
        private int _selectedScreeningId = -1;
        private int _selectedSeatId = -1;

        public MainWindow()
        {
            InitializeComponent();
            LoadScreenings();
        }

        private void LoadScreenings()
        {
            DgScreenings.ItemsSource = _db.GetScreenings().DefaultView;
        }

        private void DgScreenings_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgScreenings.SelectedItem is System.Data.DataRowView row)
            {
                _selectedScreeningId = (int)row["id"];
                DgSeats.ItemsSource = _db.GetSeats(_selectedScreeningId).DefaultView;
            }
        }

        private void DgSeats_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgSeats.SelectedItem is System.Data.DataRowView row)
            {
                _selectedSeatId = (int)row["id"];
            }
        }

        private void BtnSell_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedScreeningId == -1 || _selectedSeatId == -1)
            {
                MessageBox.Show("Выберите сеанс и место!", "Внимание");
                return;
            }

            if (!int.TryParse(TbCustomerId.Text, out int customerId))
            {
                MessageBox.Show("Введите корректный ID клиента!", "Ошибка");
                return;
            }

            // Вызов транзакционной операции из слоя данных
            string result = _db.SellTicket(_selectedScreeningId, _selectedSeatId, customerId);
            MessageBox.Show(result, "Результат");

            // Обновляем схему мест (чтобы купленное место стало красным/занятым)
            DgSeats.ItemsSource = _db.GetSeats(_selectedScreeningId).DefaultView;
        }

        private void BtnUpdateReport_Click(object sender, RoutedEventArgs e)
        {
            DgReport.ItemsSource = _db.GetReport().DefaultView;
        }

        private void BtnCancelTicket_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(TbTicketId.Text, out int ticketId))
            {
                _db.CancelTicket(ticketId);
                MessageBox.Show("Билет отменен (удален из БД).");
                DgSeats.ItemsSource = _db.GetSeats(_selectedScreeningId).DefaultView;
            }
        }
    }
}