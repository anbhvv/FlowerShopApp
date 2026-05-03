using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FlowerShopApp.Data;
using FlowerShopApp.Models;

namespace FlowerShopApp.Views
{
    public partial class SaleEditWindow : Window
    {
        private DatabaseHelper _db;
        private List<Client> _clients;
        private List<Product> _products;
        private Product _selectedProduct;

        public SaleEditWindow(DatabaseHelper db)
        {
            InitializeComponent();
            _db = db;

            LoadClients();
            LoadProducts();

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => { DialogResult = false; Close(); };
        }

        private void LoadClients()
        {
            _clients = _db.GetClients();
            cmbClient.Items.Clear();

            // Добавляем опцию "Без клиента"
            cmbClient.Items.Add(new ComboBoxItem { Content = "🔹 Без клиента (розничная продажа)", Tag = -1 });

            // Добавляем всех клиентов
            foreach (var client in _clients)
            {
                cmbClient.Items.Add(client);
            }

            cmbClient.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            _products = _db.GetProducts().Where(p => p.Quantity > 0).ToList();
            cmbProduct.Items.Clear();

            foreach (var product in _products)
            {
                cmbProduct.Items.Add(product);
            }

            if (cmbProduct.Items.Count > 0)
                cmbProduct.SelectedIndex = 0;
        }

        private void CmbProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedProduct = cmbProduct.SelectedItem as Product;
            if (_selectedProduct != null)
            {
                tbProductInfo.Text = $"💰 Цена: {_selectedProduct.Price:C} | 📦 В наличии: {_selectedProduct.Quantity} шт.";
                CalculateTotal();
            }
        }

        private void TxtQuantity_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalculateTotal();
        }

        private void BtnMinus_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtQuantity.Text, out int quantity) && quantity > 1)
            {
                txtQuantity.Text = (quantity - 1).ToString();
            }
        }

        private void BtnPlus_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtQuantity.Text, out int quantity))
            {
                int maxQuantity = _selectedProduct?.Quantity ?? 999;
                if (quantity < maxQuantity)
                {
                    txtQuantity.Text = (quantity + 1).ToString();
                }
                else
                {
                    MessageBox.Show($"Недостаточно товара на складе. Доступно: {maxQuantity} шт.",
                        "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void CalculateTotal()
        {
            if (_selectedProduct != null && int.TryParse(txtQuantity.Text, out int quantity))
            {
                decimal total = _selectedProduct.Price * quantity;
                tbTotal.Text = total.ToString("C");
            }
            else
            {
                tbTotal.Text = "0 ₽";
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            // Проверка выбора товара
            if (_selectedProduct == null)
            {
                MessageBox.Show("Выберите товар", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка количества
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка остатка
            if (quantity > _selectedProduct.Quantity)
            {
                MessageBox.Show($"Недостаточно товара на складе. Доступно: {_selectedProduct.Quantity} шт.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем клиента
            int? clientId = null;
            string clientName = null;

            if (cmbClient.SelectedItem is Client selectedClient)
            {
                clientId = selectedClient.Id;
                clientName = selectedClient.FullName;
            }
            else if (cmbClient.SelectedItem is ComboBoxItem item && (int)item.Tag == -1)
            {
                clientId = null;
                clientName = "Розничный покупатель";
            }

            // Создаем продажу
            var sale = new Sale
            {
                SaleDate = DateTime.Now,
                ClientId = clientId,
                ProductId = _selectedProduct.Id,
                Quantity = quantity,
                TotalAmount = _selectedProduct.Price * quantity,
                PaymentMethod = (cmbPayment.SelectedItem as ComboBoxItem)?.Content.ToString()
            };

            // Сохраняем в базу
            try
            {
                _db.AddSale(sale);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении продажи: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}