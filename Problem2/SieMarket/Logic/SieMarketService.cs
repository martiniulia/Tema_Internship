using System;
using System.Collections.Generic;
using System.Linq;
using SieMarket.Interface;
using SieMarket.Models;

namespace SieMarket.Logic
{
    public class SieMarketService : ISieMarketService
    {
        private List<Order> orders;

        public SieMarketService()
        {
            orders = new List<Order>();
        }

        public void AddOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));
            orders.Add(order);
        }

        public List<Order> GetAllOrders()
        {
            return orders;
        }

        public List<Order> GetOrdersByCustomer(Customer customer)
        {
            return orders.Where(o => o.Customer == customer).ToList();
        }
        public Customer FindTopSpendingCustomer()
        {
            if (orders.Count == 0)
                return null;

            return orders
                .GroupBy(o => o.Customer)
                .Select(g => new { Customer = g.Key, TotalSpent = g.Sum(o => o.GetFinalPrice()) })
                .OrderByDescending(x => x.TotalSpent)
                .First()
                .Customer;
        }
        public List<(string ProductName, int TotalQuantitySold)> GetPopularProducts()
        {
            if (orders.Count == 0)
                return new List<(string, int)>();

            return orders
                .SelectMany(o => o.Items)
                .GroupBy(item => item.ProductName)
                .Select(g => (ProductName: g.Key, TotalQuantitySold: g.Sum(item => item.Quantity)))
                .OrderByDescending(x => x.TotalQuantitySold)
                .ToList();
        }
    }
}