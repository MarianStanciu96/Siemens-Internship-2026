using System;
using System.Collections.Generic;
using System.Linq;

namespace SieMarketApp
{
    // 2.1: Definirea claselor cu atributele cerute
    public class OrderItem
    {
        public required string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public required string CustomerName { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        // 2.2: Metodă pentru calculul prețului cu discount de 10% (>500€)
        public decimal GetFinalPrice()
        {
            decimal total = Items.Sum(i => i.UnitPrice * i.Quantity);
            // Aplică discountul de 10% dacă totalul depășește 500
            return total > 500 ? total * 0.9m : total;
        }
    }

    public class StoreManager
    {
        // 2.3: Metodă separată pentru găsirea clientului cu cele mai mari cheltuieli
        public string GetTopSpender(List<Order> orders)
        {
            if (orders == null || !orders.Any()) return "N/A";

            return orders
                .GroupBy(o => o.CustomerName)
                .OrderByDescending(group => group.Sum(o => o.GetFinalPrice()))
                .Select(group => group.Key)
                .FirstOrDefault() ?? "N/A";
        }

        // 2.4: Metodă separată pentru produse populare
        // Sortează produsele populare descrescător după cantitate
        public List<(string Name, int TotalQty)> GetPopularProducts(List<Order> orders)
        {
            return orders
                .SelectMany(o => o.Items)
                .GroupBy(i => i.ProductName)
                .Select(g => (Name: g.Key, TotalQty: g.Sum(i => i.Quantity)))
                .OrderByDescending(p => p.TotalQty) // [CRITIC] Sortare adăugată
                .ToList();
        }
    }

    class Program
    {
        static void Main()
        {
            // Date de test
            var orders = new List<Order>
            {
                new Order { OrderId = 1, CustomerName = "Andrei", Items = { new OrderItem { ProductName = "Laptop", Quantity = 1, UnitPrice = 1200 } } },
                new Order { OrderId = 2, CustomerName = "Maria", Items = { new OrderItem { ProductName = "Mouse", Quantity = 5, UnitPrice = 25 } } },
                new Order { OrderId = 3, CustomerName = "Andrei", Items = { new OrderItem { ProductName = "Tastatura", Quantity = 1, UnitPrice = 100 } } },
                new Order { OrderId = 4, CustomerName = "Maria", Items = { new OrderItem { ProductName = "Monitor", Quantity = 2, UnitPrice = 300 } } }
            };

            StoreManager manager = new StoreManager();

            // 2.3 Apel metodă
            string topSpender = manager.GetTopSpender(orders);
            Console.WriteLine($"Cel mai mare cheltuitor: {topSpender}");

            // 2.4 Apel metodă bonus
            var popularProducts = manager.GetPopularProducts(orders);
            Console.WriteLine("\nTop Produse Populare (descrescător):");
            foreach (var p in popularProducts)
            {
                Console.WriteLine($"- {p.Name}: {p.TotalQty} bucăți vândute");
            }
        }
    }
}