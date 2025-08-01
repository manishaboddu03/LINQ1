using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ1
{
    internal class Program
    {
        static void Main(string[] args) { }
            public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
        }

        List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 80000 },
            new Product { Id = 2, Name = "Mouse", Price = 500 },
            new Product { Id = 3, Name = "Keyboard", Price = 1500 },
            new Product { Id = 4, Name = "Monitor", Price = 12000 }
        };

    }
}

