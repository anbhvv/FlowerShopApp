using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FlowerShopApp.Data;
using FlowerShopApp.Models;

namespace FlowerShopApp.Views
{
    public partial class ClientsControl : UserControl
    {
        private MainWindow _mainWindow;

        public ClientsControl(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;

            LoadClients();

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            txtSearch.TextChanged += TxtSearch_TextChanged;
        }

        private void LoadClients()
        {
            var clients = _mainWindow.db.GetClients();
            dgClients.ItemsSource = clients;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var client = new Client { RegistrationDate = DateTime.Now };
            var window = new ClientEditWindow(client, _mainWindow.db);
            if (window.ShowDialog() == true)
            {
                _mainWindow.db.AddClient(client);
                LoadClients();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var client = dgClients.SelectedItem as Client;
            if (client == null)
            {
                MessageBox.Show("Выберите клиента", "Внимание");
                return;
            }

            var window = new ClientEditWindow(client, _mainWindow.db);
            if (window.ShowDialog() == true)
            {
                _mainWindow.db.UpdateClient(client);
                LoadClients();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var client = dgClients.SelectedItem as Client;
            if (client == null)
            {
                MessageBox.Show("Выберите клиента", "Внимание");
                return;
            }

            if (MessageBox.Show($"Удалить {client.FullName}?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _mainWindow.db.DeleteClient(client.Id);
                LoadClients();
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = txtSearch.Text;
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadClients();
            }
            else
            {
                var clients = _mainWindow.db.SearchClients(searchText);
                dgClients.ItemsSource = clients;
            }
        }
    }
}