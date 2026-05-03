using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FlowerShopApp.Models;

namespace FlowerShopApp.Data
{
    public class DatabaseHelper
    {
        // Строка подключения к базе данных
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FlowerShopDB;Integrated Security=True";

        //РАБОТА С КЛИЕНТАМИ

        // Получить всех клиентов
        public List<Client> GetClients()
        {
            List<Client> clients = new List<Client>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Clients ORDER BY FullName";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    clients.Add(new Client
                    {
                        Id = (int)reader["Id"],
                        FullName = reader["FullName"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        Email = reader["Email"]?.ToString(),
                        RegistrationDate = (DateTime)reader["RegistrationDate"],
                        TotalPurchases = (decimal)reader["TotalPurchases"]
                    });
                }
            }

            return clients;
        }

        // Добавить клиента
        public void AddClient(Client client)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Clients (FullName, Phone, Email, RegistrationDate, TotalPurchases) 
                                 VALUES (@FullName, @Phone, @Email, @RegistrationDate, @TotalPurchases)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FullName", client.FullName);
                cmd.Parameters.AddWithValue("@Phone", client.Phone);
                cmd.Parameters.AddWithValue("@Email", (object)client.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RegistrationDate", client.RegistrationDate);
                cmd.Parameters.AddWithValue("@TotalPurchases", client.TotalPurchases);
                cmd.ExecuteNonQuery();
            }
        }

        // Обновить клиента
        public void UpdateClient(Client client)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Clients SET FullName=@FullName, Phone=@Phone, Email=@Email 
                                 WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", client.Id);
                cmd.Parameters.AddWithValue("@FullName", client.FullName);
                cmd.Parameters.AddWithValue("@Phone", client.Phone);
                cmd.Parameters.AddWithValue("@Email", (object)client.Email ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        // Удалить клиента
        public void DeleteClient(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Clients WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        // Поиск клиентов
        public List<Client> SearchClients(string searchText)
        {
            List<Client> clients = new List<Client>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM Clients 
                                 WHERE FullName LIKE @Search OR Phone LIKE @Search 
                                 ORDER BY FullName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Search", "%" + searchText + "%");
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    clients.Add(new Client
                    {
                        Id = (int)reader["Id"],
                        FullName = reader["FullName"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        Email = reader["Email"]?.ToString(),
                        RegistrationDate = (DateTime)reader["RegistrationDate"],
                        TotalPurchases = (decimal)reader["TotalPurchases"]
                    });
                }
            }

            return clients;
        }

        // РАБОТА С ТОВАРАМИ

        // Получить все товары
        public List<Product> GetProducts()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Products ORDER BY Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Category = reader["Category"]?.ToString(),
                        Price = (decimal)reader["Price"],
                        Quantity = (int)reader["Quantity"]
                    });
                }
            }

            return products;
        }

        // Добавить товар
        public void AddProduct(Product product)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Products (Name, Category, Price, Quantity) 
                                 VALUES (@Name, @Category, @Price, @Quantity)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@Category", (object)product.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", product.Price);
                cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                cmd.ExecuteNonQuery();
            }
        }

        // Обновить товар
        public void UpdateProduct(Product product)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Products SET Name=@Name, Category=@Category, Price=@Price, Quantity=@Quantity 
                                 WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", product.Id);
                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@Category", (object)product.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", product.Price);
                cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                cmd.ExecuteNonQuery();
            }
        }

        // Удалить товар
        public void DeleteProduct(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Products WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        // РАБОТА С ПРОДАЖАМИ

        // Получить все продажи
        public List<Sale> GetSales()
        {
            List<Sale> sales = new List<Sale>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT s.*, c.FullName as ClientName, p.Name as ProductName
                                 FROM Sales s
                                 LEFT JOIN Clients c ON s.ClientId = c.Id
                                 JOIN Products p ON s.ProductId = p.Id
                                 ORDER BY s.SaleDate DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    sales.Add(new Sale
                    {
                        Id = (int)reader["Id"],
                        SaleDate = (DateTime)reader["SaleDate"],
                        ClientId = reader["ClientId"] == DBNull.Value ? (int?)null : (int)reader["ClientId"],
                        ClientName = reader["ClientName"]?.ToString(),
                        ProductId = (int)reader["ProductId"],
                        ProductName = reader["ProductName"].ToString(),
                        Quantity = (int)reader["Quantity"],
                        TotalAmount = (decimal)reader["TotalAmount"],
                        PaymentMethod = reader["PaymentMethod"].ToString()
                    });
                }
            }

            return sales;
        }

        // Добавить продажу
        public void AddSale(Sale sale)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Добавляем продажу
                string query = @"INSERT INTO Sales (SaleDate, ClientId, ProductId, Quantity, TotalAmount, PaymentMethod) 
                                 VALUES (@SaleDate, @ClientId, @ProductId, @Quantity, @TotalAmount, @PaymentMethod)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SaleDate", sale.SaleDate);
                cmd.Parameters.AddWithValue("@ClientId", (object)sale.ClientId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProductId", sale.ProductId);
                cmd.Parameters.AddWithValue("@Quantity", sale.Quantity);
                cmd.Parameters.AddWithValue("@TotalAmount", sale.TotalAmount);
                cmd.Parameters.AddWithValue("@PaymentMethod", sale.PaymentMethod);
                cmd.ExecuteNonQuery();

                // Обновляем остаток товара
                string updateProductQuery = "UPDATE Products SET Quantity = Quantity - @Quantity WHERE Id = @ProductId";
                SqlCommand updateCmd = new SqlCommand(updateProductQuery, conn);
                updateCmd.Parameters.AddWithValue("@Quantity", sale.Quantity);
                updateCmd.Parameters.AddWithValue("@ProductId", sale.ProductId);
                updateCmd.ExecuteNonQuery();

                // Если есть клиент, обновляем сумму его покупок
                if (sale.ClientId.HasValue)
                {
                    string updateClientQuery = @"UPDATE Clients 
                                                 SET TotalPurchases = TotalPurchases + @Amount 
                                                 WHERE Id = @ClientId";
                    SqlCommand updateClientCmd = new SqlCommand(updateClientQuery, conn);
                    updateClientCmd.Parameters.AddWithValue("@Amount", sale.TotalAmount);
                    updateClientCmd.Parameters.AddWithValue("@ClientId", sale.ClientId.Value);
                    updateClientCmd.ExecuteNonQuery();
                }
            }
        }

        // Получить продажи за период
        public List<Sale> GetSalesByPeriod(DateTime startDate, DateTime endDate)
        {
            List<Sale> sales = new List<Sale>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT s.*, c.FullName as ClientName, p.Name as ProductName
                                 FROM Sales s
                                 LEFT JOIN Clients c ON s.ClientId = c.Id
                                 JOIN Products p ON s.ProductId = p.Id
                                 WHERE s.SaleDate >= @StartDate AND s.SaleDate <= @EndDate
                                 ORDER BY s.SaleDate DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    sales.Add(new Sale
                    {
                        Id = (int)reader["Id"],
                        SaleDate = (DateTime)reader["SaleDate"],
                        ClientId = reader["ClientId"] == DBNull.Value ? (int?)null : (int)reader["ClientId"],
                        ClientName = reader["ClientName"]?.ToString(),
                        ProductId = (int)reader["ProductId"],
                        ProductName = reader["ProductName"].ToString(),
                        Quantity = (int)reader["Quantity"],
                        TotalAmount = (decimal)reader["TotalAmount"],
                        PaymentMethod = reader["PaymentMethod"].ToString()
                    });
                }
            }

            return sales;
        }

        // Получить топ товаров за период
        public DataTable GetTopProducts(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT TOP 5 p.Name as Товар, SUM(s.Quantity) as Количество, SUM(s.TotalAmount) as Сумма
                                 FROM Sales s
                                 JOIN Products p ON s.ProductId = p.Id
                                 WHERE s.SaleDate >= @StartDate AND s.SaleDate <= @EndDate
                                 GROUP BY p.Name
                                 ORDER BY SUM(s.Quantity) DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }

            return dt;
        }
    }
}