using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FlowerShopApp.Data;

namespace FlowerShopApp.Views
{
    public partial class AnalyticsControl : UserControl
    {
        private MainWindow _mainWindow;

        public AnalyticsControl(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;

            // Устанавливаем даты
            dpStartDate.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dpEndDate.SelectedDate = DateTime.Now;

            btnAnalyze.Click += BtnAnalyze_Click;
            btnExport.Click += BtnExport_Click;

            Analyze();
        }

        private void BtnAnalyze_Click(object sender, RoutedEventArgs e)
        {
            Analyze();
        }

        private void Analyze()
        {
            try
            {
                var startDate = dpStartDate.SelectedDate ?? DateTime.Now.AddMonths(-1);
                var endDate = dpEndDate.SelectedDate ?? DateTime.Now;
                endDate = endDate.AddDays(1).AddSeconds(-1);

                var sales = _mainWindow.db.GetSalesByPeriod(startDate, endDate);

                decimal revenue = sales.Sum(s => s.TotalAmount);
                tbRevenue.Text = revenue.ToString("C");

                tbSalesCount.Text = sales.Count.ToString();

                decimal averageCheck = sales.Count > 0 ? revenue / sales.Count : 0;
                tbAverageCheck.Text = averageCheck.ToString("C");

                DataTable topProducts = _mainWindow.db.GetTopProducts(startDate, endDate);
                dgTopProducts.ItemsSource = topProducts.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var startDate = dpStartDate.SelectedDate ?? DateTime.Now.AddMonths(-1);
                var endDate = dpEndDate.SelectedDate ?? DateTime.Now;

                var sales = _mainWindow.db.GetSalesByPeriod(startDate, endDate);

                if (sales.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                string fileName = $"Отчет_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.csv";
                string filePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

                using (var writer = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine("Дата;Клиент;Товар;Количество;Сумма;Оплата");

                    foreach (var sale in sales)
                    {
                        writer.WriteLine($"{sale.SaleDate:dd.MM.yyyy HH:mm};" +
                                       $"{sale.ClientName ?? "Розничный"};" +
                                       $"{sale.ProductName};" +
                                       $"{sale.Quantity};" +
                                       $"{sale.TotalAmount};" +
                                       $"{sale.PaymentMethod}");
                    }

                    writer.WriteLine();
                    writer.WriteLine($"Итого;{sales.Count} продаж;;;{sales.Sum(s => s.TotalAmount)};");
                }

                MessageBox.Show($"Отчет сохранен: {fileName}", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}