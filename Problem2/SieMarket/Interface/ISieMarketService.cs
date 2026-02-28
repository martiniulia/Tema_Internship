using System.Collections.Generic;
using SieMarket.Models;

namespace SieMarket.Interface
{
    public interface ISieMarketService
    {
        void AddOrder(Order order);
        List<Order> GetAllOrders();
        List<Order> GetOrdersByCustomer(Customer customer);
        Customer FindTopSpendingCustomer();
        List<(string ProductName, int TotalQuantitySold)> GetPopularProducts();
    }
}