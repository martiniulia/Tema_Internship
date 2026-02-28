using System;
using SieMarket.Models;
using SieMarket.Tests;
using SieMarket.Logic;

namespace SieMarket
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var sieMarket = new SieMarketService();

            var mihaiPopa = new Customer("Mihai Popa");
            var anaGrigore = new Customer("Ana Grigore");
            var lucaRotar = new Customer("Luca Rotar");
            var maraAnca = new Customer("Mara Anca");
            var raulRosca = new Customer("Raul Rosca");

            var order1 = new Order(1, mihaiPopa, DateTime.Now.AddDays(-5));
            order1.AddItem(new OrderItem("Laptop", 1, 450m));
            order1.AddItem(new OrderItem("Mouse", 2, 15m));
            sieMarket.AddOrder(order1);

            var order2 = new Order(2, anaGrigore, DateTime.Now.AddDays(-4));
            order2.AddItem(new OrderItem("Smartphone", 2, 300m));
            order2.AddItem(new OrderItem("Headphones", 1, 100m));
            sieMarket.AddOrder(order2);

            var order3 = new Order(3, lucaRotar, DateTime.Now.AddDays(-3));
            order3.AddItem(new OrderItem("Monitor", 2, 280m));
            order3.AddItem(new OrderItem("Keyboard", 1, 50m));
            sieMarket.AddOrder(order3);

            var order4 = new Order(4, maraAnca, DateTime.Now.AddDays(-2));
            order4.AddItem(new OrderItem("Laptop", 1, 450m));
            order4.AddItem(new OrderItem("Mouse", 1, 15m));
            order4.AddItem(new OrderItem("Headphones", 1, 100m));
            sieMarket.AddOrder(order4);

            var order5 = new Order(5, raulRosca, DateTime.Now.AddDays(-1));
            order5.AddItem(new OrderItem("Tablet", 1, 350m));
            order5.AddItem(new OrderItem("Mouse", 3, 15m));
            sieMarket.AddOrder(order5);

            var order6 = new Order(6, lucaRotar, DateTime.Now.AddDays(-1));
            order6.AddItem(new OrderItem("Tablet", 2, 350m));
            order6.AddItem(new OrderItem("Mouse", 1, 50m));
            sieMarket.AddOrder(order6);

            Console.WriteLine("Order Details\n");
            foreach (var order in sieMarket.GetAllOrders())
            {
                Console.WriteLine($"Order {order.OrderId} - {order.Customer.Name}");
                Console.WriteLine($"Date: {order.OrderDate:yyyy-MM-dd}");
                Console.WriteLine("Items:");
                foreach (var item in order.Items)
                    Console.WriteLine($"  - {item}");
                Console.WriteLine($"Subtotal: €{order.GetSubtotal():F2}");
                Console.WriteLine($"Discount: €{order.GetDiscountAmount():F2}");
                Console.WriteLine($"Final Price: €{order.GetFinalPrice():F2}");
                Console.WriteLine();
            }

            Console.WriteLine("Customer that spent the most");
            Customer topCustomer = sieMarket.FindTopSpendingCustomer();
            if (topCustomer != null)
            {
                decimal totalSpent = 0;
                foreach (var order in sieMarket.GetOrdersByCustomer(topCustomer))
                    totalSpent += order.GetFinalPrice();
                Console.WriteLine($"Customer: {topCustomer.Name}");
                Console.WriteLine($"Total Spent: €{totalSpent:F2}");
                Console.WriteLine($"Number of Orders: {sieMarket.GetOrdersByCustomer(topCustomer).Count}");
            }
            Console.WriteLine();

            Console.WriteLine("Popular Products (by quantity sold)");
            int rank = 1;
            foreach (var product in sieMarket.GetPopularProducts())
            {
                Console.WriteLine($"{rank}. {product.ProductName}: {product.TotalQuantitySold} units sold");
                rank++;
            }
            Console.WriteLine();

            SieMarketTests.RunAllTests();
            Console.ReadKey();
        }
    }
}