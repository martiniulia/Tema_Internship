using System;
using SieMarket.Models;
using SieMarket.Logic;
namespace SieMarket.Tests
{
    public class SieMarketTests
    {
        public static void RunAllTests()
        {
            Console.WriteLine("Running SieMarket Tests\n");

            TestOrderItemCalculation();
            TestDiscountApplication();
            TestNoDiscountScenario();
            TestTopSpendingCustomer();
            TestPopularProducts();
            TestEdgeCases();

            Console.WriteLine("\nAll Tests Completed");
        }

        private static void TestOrderItemCalculation()
        {
            Console.WriteLine("Test 1: Price Calculation");
            var item = new OrderItem("Laptop", 2, 500m);
            decimal expected = 1000m;
            decimal actual = item.GetTotalPrice();
            Console.WriteLine($" Expected: €{expected}, Actual: €{actual}");
            Console.WriteLine($" Result: {(expected == actual ? "PASS" : "FAIL")}\n");
        }

        private static void TestDiscountApplication()
        {
            Console.WriteLine("Test 2: Discount Application");
            var order = new Order(1, new Customer("Test"), DateTime.Now);
            order.AddItem(new OrderItem("Laptop", 1, 600m));
            Console.WriteLine($" Subtotal: €{order.GetSubtotal()}");
            Console.WriteLine($" Discount: €{order.GetDiscountAmount()}");
            Console.WriteLine($" Final Price: €{order.GetFinalPrice()}");
            Console.WriteLine($" Result: {(order.GetFinalPrice() == 540m && order.GetDiscountAmount() == 60m ? "PASS" : "FAIL")}\n");
        }

        private static void TestNoDiscountScenario()
        {
            Console.WriteLine("Test 3: No Discount");
            var order = new Order(2, new Customer("Test"), DateTime.Now);
            order.AddItem(new OrderItem("Mouse", 10, 50m));
            Console.WriteLine($" Subtotal: €{order.GetSubtotal()}");
            Console.WriteLine($" Discount: €{order.GetDiscountAmount()}");
            Console.WriteLine($" Final Price: €{order.GetFinalPrice()}");
            Console.WriteLine($" Result: {(order.GetFinalPrice() == order.GetSubtotal() && order.GetDiscountAmount() == 0 ? "PASS" : "FAIL")}\n");
        }

        private static void TestTopSpendingCustomer()
        {
            Console.WriteLine("Test 4: Find Top Spending Customer");
            var service = new SieMarketService();

            var order1 = new Order(1, new Customer("Customer A"), DateTime.Now);
            order1.AddItem(new OrderItem("Product1", 1, 600m));
            service.AddOrder(order1);

            var order2 = new Order(2, new Customer("Customer A"), DateTime.Now);
            order2.AddItem(new OrderItem("Product2", 1, 300m));
            service.AddOrder(order2);

            var order3 = new Order(3, new Customer("Customer B"), DateTime.Now);
            order3.AddItem(new OrderItem("Product3", 1, 700m));
            service.AddOrder(order3);

            Customer topCustomer = service.FindTopSpendingCustomer();
            Console.WriteLine($"  Expected: Customer A, Actual: {topCustomer?.Name}");
            Console.WriteLine($"  Result: {(topCustomer?.Name == "Customer A" ? "PASS" : "FAIL")}\n");
        }

        private static void TestPopularProducts()
        {
            Console.WriteLine("Test 5: Popular Products Ranking");
            var service = new SieMarketService();

            var order1 = new Order(1, new Customer("Customer 1"), DateTime.Now);
            order1.AddItem(new OrderItem("Mouse", 5, 15m));
            order1.AddItem(new OrderItem("Keyboard", 2, 50m));
            service.AddOrder(order1);

            var order2 = new Order(2, new Customer("Customer 2"), DateTime.Now);
            order2.AddItem(new OrderItem("Mouse", 3, 15m));
            order2.AddItem(new OrderItem("Monitor", 1, 300m));
            service.AddOrder(order2);

            var order3 = new Order(3, new Customer("Customer 3"), DateTime.Now);
            order3.AddItem(new OrderItem("Keyboard", 4, 50m));
            order3.AddItem(new OrderItem("Mouse", 2, 15m));
            service.AddOrder(order3);

            var products = service.GetPopularProducts();
            Console.WriteLine("  Expected: Mouse(10), Keyboard(6), Monitor(1)");
            for (int i = 0; i < products.Count; i++)
                Console.WriteLine($"  {i + 1}. {products[i].ProductName}: {products[i].TotalQuantitySold}");

            bool passed = products.Count == 3 &&
                          products[0].ProductName == "Mouse" && products[0].TotalQuantitySold == 10 &&
                          products[1].ProductName == "Keyboard" && products[1].TotalQuantitySold == 6 &&
                          products[2].ProductName == "Monitor" && products[2].TotalQuantitySold == 1;
            Console.WriteLine($"  Result: {(passed ? "PASS" : "FAIL")}\n");
        }

        private static void TestEdgeCases()
        {
            Console.WriteLine("Test 6: Edge Cases");

            var emptyService = new SieMarketService();
            Customer topCustomer = emptyService.FindTopSpendingCustomer();
            var products = emptyService.GetPopularProducts();
            Console.WriteLine($"  6a. Empty service - Top customer: {(topCustomer == null ? "null" : topCustomer.Name)}");
            Console.WriteLine($"  Result: {(topCustomer == null && products.Count == 0 ? "PASS" : "FAIL")}");

            var order = new Order(1, new Customer("Edge Customer"), DateTime.Now);
            order.AddItem(new OrderItem("Product", 1, 500m));
            Console.WriteLine($"  6b. Exactly €500 - Final: €{order.GetFinalPrice()}");
            Console.WriteLine($"  Result: {(order.GetFinalPrice() == 500m ? "PASS" : "FAIL")}");

            var order2 = new Order(2, new Customer("Edge Customer"), DateTime.Now);
            order2.AddItem(new OrderItem("Product", 1, 500.01m));
            Console.WriteLine($"  6c. €500.01 - Final: €{order2.GetFinalPrice():F3}");
            Console.WriteLine($"  Result: {(Math.Abs(order2.GetFinalPrice() - 450.009m) < 0.001m ? "PASS" : "FAIL")}\n");
        }
    }
}