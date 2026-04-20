using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarBuko
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Name { get; set; } // Keep for backward compatibility
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public Product() { }

        // Constructor from database
        public Product(int productId, string productName, decimal price, string imagePath)
        {
            ProductId = productId;
            ProductName = productName;
            Name = productName; // Backward compatibility
            Price = price;
            ImagePath = imagePath;
            IsActive = true;
        }

        // Constructor for creating new products (without ProductId)
        public Product(string productName, decimal price, string imagePath)
        {
            ProductId = 0;
            ProductName = productName;
            Name = productName; // Backward compatibility
            Price = price;
            ImagePath = imagePath;
            IsActive = true;
        }
    }
}
