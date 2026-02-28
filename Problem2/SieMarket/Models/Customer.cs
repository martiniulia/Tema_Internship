using System;
using System.Collections.Generic;
using System.Linq;

namespace SieMarket.Models
{
    public class Customer
    {
        public string Name { get; set; }
        public List<Order> Orders { get; set; }
        public Customer(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Customer name is required");
            Name = name;
            Orders = new List<Order>();
        }
        public void AddOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));
            Orders.Add(order);
        }
        public decimal CalculateTotalSpent()
        {
            return Orders.Sum(order => order.GetFinalPrice());
        }
    }
}
