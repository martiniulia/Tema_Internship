using System;

namespace SieMarket.Models
{
    public class OrderItem
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public OrderItem(string productName, int quantity, decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name is required");
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive");
            if (unitPrice < 0)
                throw new ArgumentException("Unit price cannot be negative");

            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        public decimal GetTotalPrice()
        {
            return Quantity * UnitPrice;
        }

        public override string ToString()
        {
            return $"{ProductName} {Quantity}x €{UnitPrice:F2}";
        }
    }
}