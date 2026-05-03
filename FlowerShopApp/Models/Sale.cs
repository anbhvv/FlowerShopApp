using System;

namespace FlowerShopApp.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public DateTime SaleDate { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; } // Для отображения
        public int ProductId { get; set; }
        public string ProductName { get; set; } // Для отображения
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
    }
}