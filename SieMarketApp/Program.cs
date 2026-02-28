using System;
using System.Collections.Generic;
using System.Linq;

namespace SieMarketApp
{
    // 2.1: Definirea datelor
    public class OrderItem
    {
        public required string ProductName { get; set; }  
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class Order
    {
        public required string CustomerName { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        // 2.2: Calcul preț cu discount
        public decimal GetFinalPrice()
        {
            decimal total = Items.Sum(i => i.UnitPrice * i.Quantity);
            return total > 500 ? total * 0.9m : total;
        }
    }

    class Program
    {
        static void Main()
        {
            // --- TESTARE ---
            var orders = new List<Order>
            {
                new Order { CustomerName = "Andrei", Items = { new OrderItem { ProductName = "Laptop", Quantity = 1, UnitPrice = 1200 } } },
                new Order { CustomerName = "Maria", Items = { new OrderItem { ProductName = "Mouse", Quantity = 2, UnitPrice = 25 } } },
                new Order { CustomerName = "Andrei", Items = { new OrderItem { ProductName = "Tastatura", Quantity = 1, UnitPrice = 100 } } }
            };

            // 2.3: Cel mai mare cheltuitor
            var topSpender = orders
                .GroupBy(o => o.CustomerName)
                .OrderByDescending(g => g.Sum(o => o.GetFinalPrice()))
                .First().Key;

            // 2.4: Produse populare (Bonus)
            var popular = orders.SelectMany(o => o.Items)
                .GroupBy(i => i.ProductName)
                .Select(g => new { Name = g.Key, TotalQty = g.Sum(i => i.Quantity) });

            // Afișare rezultate
            Console.WriteLine($"Cel mai mare cheltuitor: {topSpender}");
            Console.WriteLine("\nStoc vandut:");
            foreach (var p in popular) Console.WriteLine($"- {p.Name}: {p.TotalQty} buc.");
        }
    }
}
    