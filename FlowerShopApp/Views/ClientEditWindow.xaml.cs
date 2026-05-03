using FlowerShopApp.Data;
using FlowerShopApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FlowerShopApp.Views
{
    public partial class ClientEditWindow : Window
    {
        private Client _client;
        private DatabaseHelper _db;

        public ClientEditWindow(Client client, DatabaseHelper db)
        {
            InitializeComponent();
            _client = client;
            _db = db;

            txtFullName.Text = client.FullName;
            txtPhone.Text = client.Phone;
            txtEmail.Text = client.Email;

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => { DialogResult = false; Close(); };
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон", "Ошибка");
                return;
            }

            _client.FullName = txtFullName.Text;
            _client.Phone = txtPhone.Text;
            _client.Email = txtEmail.Text;

            DialogResult = true;
            Close();
        }
    }
}