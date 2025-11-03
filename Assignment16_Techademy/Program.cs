using Assignment16_Techademy.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqAggregationDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // --- Sample Data ---
            var people = new List<Person>
            {
                new Person { Id = 1, Name = "Alice", Age = 30, Email = "alice@example.com" },
                new Person { Id = 2, Name = "Bob", Age = 25, Email = "" },
                new Person { Id = 3, Name = "Charlie", Age = 35, Email = "charlie@example.com" },
                new Person { Id = 4, Name = "Diana", Age = 40, Email = "diana@example.com" }
            };

            var orders = new List<Order>
            {
                new Order { OrderId = 1, PersonId = 1, Amount = 100m, OrderDate = DateTime.Parse("2025-01-15") },
                new Order { OrderId = 2, PersonId = 2, Amount = 50m,  OrderDate = DateTime.Parse("2025-02-20") },
                new Order { OrderId = 3, PersonId = 1, Amount = 75m,  OrderDate = DateTime.Parse("2025-03-05") },
                new Order { OrderId = 4, PersonId = 3, Amount = 120m, OrderDate = DateTime.Parse("2025-03-15") },
                new Order { OrderId = 5, PersonId = 4, Amount = 200m, OrderDate = DateTime.Parse("2025-04-10") }
            };

            // --- 1. Aggregation Operations ---
            Console.WriteLine("1) Aggregation: total orders and sum amounts per person:");
            var totalsPerPerson = people
                .GroupJoin(orders,
                    p => p.Id,
                    o => o.PersonId,
                    (p, ords) => new
                    {
                        Person = p,
                        Orders = ords.ToList(),
                        TotalOrders = ords.Count(),
                        SumAmount = ords.Sum(x => x.Amount)
                    });

            foreach (var item in totalsPerPerson)
            {
                Console.WriteLine($"{item.Person.Name} (Id={item.Person.Id}) - Orders: {item.TotalOrders}, Sum Amount: {item.SumAmount}");
            }

            Console.WriteLine("\nAverage order amount for people older than 30:");
            var avgForOlderThan30 = people
                .Where(p => p.Age > 30)
                .Join(orders, p => p.Id, o => o.PersonId, (p, o) => o.Amount)
                .DefaultIfEmpty() // avoids exception when no matching orders
                .Average();
            Console.WriteLine($"Average (Age>30): {avgForOlderThan30}");

            Console.WriteLine("\nMin, Max and Average order amount per person:");
            var statsPerPerson = people
                .GroupJoin(orders,
                    p => p.Id,
                    o => o.PersonId,
                    (p, ords) => new
                    {
                        Person = p,
                        Orders = ords.ToList()
                    })
                .Select(x => new
                {
                    x.Person.Name,
                    Min = x.Orders.Any() ? x.Orders.Min(o => o.Amount) : 0m,
                    Max = x.Orders.Any() ? x.Orders.Max(o => o.Amount) : 0m,
                    Avg = x.Orders.Any() ? x.Orders.Average(o => o.Amount) : 0m,
                    Count = x.Orders.Count
                });

            foreach (var s in statsPerPerson)
            {
                Console.WriteLine($"{s.Name} - Count: {s.Count}, Min: {s.Min}, Max: {s.Max}, Avg: {s.Avg}");
            }

            // --- 2. Element Operators ---
            Console.WriteLine("\n2) Element Operators:");
            var dateToFind = DateTime.Parse("2025-03-05");
            var singleOnDate = orders.SingleOrDefault(o => o.OrderDate.Date == dateToFind.Date);
            if (singleOnDate != null)
                Console.WriteLine($"Single order on {dateToFind:yyyy-MM-dd}: OrderId={singleOnDate.OrderId}, PersonId={singleOnDate.PersonId}, Amount={singleOnDate.Amount}");
            else
                Console.WriteLine($"No single order found on {dateToFind:yyyy-MM-dd}");

            var firstOver150 = orders.FirstOrDefault(o => o.Amount > 150m);
            if (firstOver150 != null)
                Console.WriteLine($"First order with amount > 150: OrderId={firstOver150.OrderId}, Amount={firstOver150.Amount}");
            else
                Console.WriteLine("No order with amount > 150 found.");

            // --- 3. Quantifier Operators ---
            Console.WriteLine("\n3) Quantifier Operators:");
            bool allHaveOrder = people.All(p => orders.Any(o => o.PersonId == p.Id));
            Console.WriteLine($"All people placed at least one order? {allHaveOrder}");

            bool anyOver250 = orders.Any(o => o.Amount > 250m);
            Console.WriteLine($"Any order amount > 250? {anyOver250}");

            // --- 4. Collection Conversion to Dictionary<string, List<Order>> ---
            Console.WriteLine("\n4) Convert orders to Dictionary<PersonName -> List<Order>> and display counts:");
            var ordersByPersonName = orders
                .GroupBy(o => people.FirstOrDefault(p => p.Id == o.PersonId)?.Name ?? "Unknown")
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var kv in ordersByPersonName)
            {
                Console.WriteLine($"{kv.Key} -> Orders Count = {kv.Value.Count}");
            }

            // Also display number of orders each person has (including people with zero orders)
            Console.WriteLine("\nNumber of orders per person (including zero):");
            var orderCountPerPerson = people
                .Select(p => new
                {
                    p.Name,
                    Count = orders.Count(o => o.PersonId == p.Id)
                });

            foreach (var oc in orderCountPerPerson)
                Console.WriteLine($"{oc.Name} -> {oc.Count}");

            // End
            Console.WriteLine("\n--- End of results ---");
        }
    }
}
