using System;
using System.Collections.Generic;
using System.Linq;

namespace SieMarket.Models
{
    public class Order
    {
        private const decimal DiscountThreshold = 500m;
        private const decimal DiscountRate = 0.10m;

        public int OrderId { get; set; }
        public Customer Customer { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItem> Items { get; set; }

        public Order(int orderId, Customer customer, DateTime orderDate)
        {
            if (orderId <= 0)
                throw new ArgumentException("Order ID must be positive.");
            if (customer == null)
                throw new ArgumentException("Customer is required.");

            OrderId = orderId;
            Customer = customer;
            OrderDate = orderDate;
            Items = new List<OrderItem>();
        }

        public void AddItem(OrderItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));
            Items.Add(item);
        }

        public decimal GetSubtotal()
        {
            return Items.Sum(item => item.GetTotalPrice());
        }

        public decimal GetDiscountAmount()
        {
            decimal subtotal = GetSubtotal();
            if (subtotal > DiscountThreshold)
                return subtotal * DiscountRate;

            return 0m;
        }

        public decimal GetFinalPrice()
        {
            return GetSubtotal() - GetDiscountAmount();
        }
    }
}