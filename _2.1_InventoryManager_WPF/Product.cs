using System;
using System.Collections.Generic;
using System.Text;

namespace _2._1_InventoryManager_WPF
{
    internal class Product
    {
        public string Id { get ; private set; }
        public string Name { get ; private set; }
        public string Category { get; private set; }
        public int StockQuantity { get; private set; }
        public decimal Price { get; private set; }

        public Product(string name, string category, int stockQuantity, decimal price)
        {
            Id = Guid.NewGuid().ToString().Substring(0,4);
            Name = name;
            Category  = category;
            StockQuantity = stockQuantity;
            Price = price;
        }
    }
}
