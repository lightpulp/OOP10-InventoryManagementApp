using System;

namespace InventoryManagementApp
{
    public class Product
    {
        // Properties
        public int ProductID { get; set; }

        public string Name { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Supplier { get; set; }
        public DateTime DateAdded { get; set; }
        public string ImagePath { get; set; }

        // Default constructor - required for database operations
        public Product()
        {
            // Initialize with default values
            Name = "";
            Category = "";
            Supplier = "";
            ImagePath = "";
            DateAdded = DateTime.Now;
        }

        // Parameterized constructor for convenience
        public Product(string name, string category, int quantity, decimal price,
                      string supplier, DateTime dateAdded, string imagePath)
        {
            Name = name;
            Category = category;
            Quantity = quantity;
            Price = price;
            Supplier = supplier;
            DateAdded = dateAdded;
            ImagePath = imagePath;
        }

        // Validation methods (optional)
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(Category) &&
                   Quantity >= 0 &&
                   Price >= 0;
        }
    }
}