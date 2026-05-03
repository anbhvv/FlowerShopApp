using System;
using System.Windows;
using FlowerShopApp.Data;
using FlowerShopApp.Views;

namespace FlowerShopApp
{
    public partial class MainWindow : Window
    {
        // Это наша база данных (помощник для работы с БД)
        public DatabaseHelper db = new DatabaseHelper();

        // Это ссылки на текущие контролы (чтобы можно было их обновлять)
        private ProductsControl _currentProductsControl;
        private SalesControl _currentSalesControl;

        public MainWindow()
        {
            InitializeComponent();

            // Подключаем обработчики кнопок
            btnClients.Click += (s, e) => ShowClients();
            btnProducts.Click += (s, e) => ShowProducts();
            btnSales.Click += (s, e) => ShowSales();
            btnAnalytics.Click += (s, e) => ShowAnalytics();

            // Показываем клиентов по умолчанию
            ShowClients();
        }

        // Показываем вкладку с клиентами
        private void ShowClients()
        {
            var clientsControl = new ClientsControl(this);
            ContentArea.Child = clientsControl;
        }

        // Показываем вкладку с товарами
        private void ShowProducts()
        {
            // СОЗДАЕМ НОВЫЙ КОНТРОЛ И СОХРАНЯЕМ ССЫЛКУ НА НЕГО
            _currentProductsControl = new ProductsControl(this);
            ContentArea.Child = _currentProductsControl;
        }

        // Показываем вкладку с продажами
        private void ShowSales()
        {
            // СОЗДАЕМ НОВЫЙ КОНТРОЛ И СОХРАНЯЕМ ССЫЛКУ НА НЕГО
            _currentSalesControl = new SalesControl(this);
            ContentArea.Child = _currentSalesControl;
        }

        // Показываем вкладку с аналитикой
        private void ShowAnalytics()
        {
            var analyticsControl = new AnalyticsControl(this);
            ContentArea.Child = analyticsControl;
        }

        // ДЛЯ ОБНОВЛЕНИЯ ТОВАРОВ
        // Этот метод вызывается из SaleEditWindow после оформления продажи
        public void RefreshProducts()
        {
            // Проверяем, открыта ли сейчас вкладка с товарами
            if (_currentProductsControl != null)
            {
                // Если открыта - обновляем список товаров
                _currentProductsControl.RefreshProductsList();
            }
        }

        // Этот метод для обновления продаж
        public void RefreshSales()
        {
            if (_currentSalesControl != null)
            {
                _currentSalesControl.LoadSales();
            }
        }
    }
}