using System;
using System.Windows;
using System.Windows.Controls;
using FlowerShopApp.Data;
using FlowerShopApp.Models;

namespace FlowerShopApp.Views
{
    public partial class ProductEditWindow : Window
    {
        private Product _product;
        private DatabaseHelper _db;

        public ProductEditWindow(Product product, DatabaseHelper db)
        {
            InitializeComponent();
            _product = product;
            _db = db;

            // Заполняем поля
            txtName.Text = product.Name;
            txtPrice.Text = product.Price.ToString();
            txtQuantity.Text = product.Quantity.ToString();

            // Выбираем категорию
            if (!string.IsNullOrEmpty(product.Category))
            {
                for (int i = 0; i < cmbCategory.Items.Count; i++)
                {
                    if (cmbCategory.Items[i] is ComboBoxItem item && item.Content.ToString().Replace("🌹 ", "").Replace("🌷 ", "")
                        .Replace("🌸 ", "").Replace("🌼 ", "").Replace("💐 ", "")
                        .Replace("🎍 ", "").Replace("🌿 ", "") == product.Category)
                    {
                        cmbCategory.SelectedIndex = i;
                        break;
                    }
                }
            }

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => { DialogResult = false; Close(); };
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            // Проверка названия
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название товара", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }

            // Проверка цены
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Введите корректную цену (например: 150)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPrice.Focus();
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show("Цена должна быть больше 0", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPrice.Focus();
                return;
            }

            // Проверка количества
            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Введите корректное количество", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtQuantity.Focus();
                return;
            }

            if (quantity < 0)
            {
                MessageBox.Show("Количество не может быть отрицательным", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtQuantity.Focus();
                return;
            }

            // Сохраняем данные
            _product.Name = txtName.Text;

            // Получаем категорию без эмодзи
            var selectedCategory = cmbCategory.SelectedItem as ComboBoxItem;
            if (selectedCategory != null)
            {
                string category = selectedCategory.Content.ToString();
                // Убираем эмодзи
                _product.Category = category.Substring(2);
            }

            _product.Price = price;
            _product.Quantity = quantity;

            DialogResult = true;
            Close();
        }
    }
}