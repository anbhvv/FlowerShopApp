using System;
using System.Windows;
using System.Windows.Controls;
using FlowerShopApp.Data;

namespace FlowerShopApp.Views
{
    public partial class SalesControl : UserControl
    {
        private MainWindow _mainWindow;
        private object dgSales;

        public SalesControl(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            LoadSales();
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        // ⭐⭐⭐ ПУБЛИЧНЫЙ МЕТОД ДЛЯ ЗАГРУЗКИ ПРОДАЖ ⭐⭐⭐
        public void LoadSales()
        {
            try
            {
                var sales = _mainWindow.db.GetSales();
                dgSales.ItemsSource = sales;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}