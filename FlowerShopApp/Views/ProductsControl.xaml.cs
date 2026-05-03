using System;
using System.Windows;
using System.Windows.Controls;
using FlowerShopApp.Data;
using FlowerShopApp.Models;

namespace FlowerShopApp.Views
{
    public partial class ProductsControl : UserControl
    {
        private MainWindow _mainWindow;

        public ProductsControl(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;

            LoadProducts();

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
        }

        // Метод для загрузки товаров из базы данных
        private void LoadProducts()
        {
            try
            {
                var products = _mainWindow.db.GetProducts();
                dgProducts.ItemsSource = products;
                tbStatus.Text = $"✅ Загружено товаров: {products.Count}";
            }
            catch (Exception ex)
            {
                tbStatus.Text = $"❌ Ошибка загрузки: {ex.Message}";
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ⭐⭐⭐ НОВЫЙ МЕТОД ДЛЯ ОБНОВЛЕНИЯ СПИСКА ТОВАРОВ ⭐⭐⭐
        // Этот метод будет вызываться из MainWindow после оформления продажи
        // или после любых изменений в товарах
        public void RefreshProductsList()
        {
            // Просто перезагружаем список товаров из базы данных
            LoadProducts();
            tbStatus.Text = "✅ Список товаров обновлен";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var product = new Product();
            var window = new ProductEditWindow(product, _mainWindow.db);
            if (window.ShowDialog() == true)
            {
                try
                {
                    _mainWindow.db.AddProduct(product);
                    LoadProducts();
                    tbStatus.Text = $"✅ Товар \"{product.Name}\" добавлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var product = dgProducts.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Выберите товар для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var window = new ProductEditWindow(product, _mainWindow.db);
            if (window.ShowDialog() == true)
            {
                try
                {
                    _mainWindow.db.UpdateProduct(product);
                    LoadProducts();
                    tbStatus.Text = $"✅ Товар \"{product.Name}\" обновлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var product = dgProducts.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Выберите товар для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить товар \"{product.Name}\"?\n\n" +
                $"Цена: {product.Price:C}\nОстаток: {product.Quantity} шт.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _mainWindow.db.DeleteProduct(product.Id);
                    LoadProducts();
                    tbStatus.Text = $"🗑️ Товар \"{product.Name}\" удален";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}\n\n" +
                        "Возможно, товар участвует в продажах.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}