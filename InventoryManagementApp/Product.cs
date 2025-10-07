using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementApp
{
    public class Product
    {
        private string name;
        private string category;
        private int quantity;
        private decimal price;

        public Product(string name, string category, int quantity, decimal price)
        {
            Name = name;
            Category = category;
            Quantity = quantity;
            Price = price;
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    name = value;
                else
                    throw new ArgumentException("Name cannot be empty");
            }
        }

        public string Category
        {
            get { return category; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    category = value;
                else
                    throw new ArgumentException("Category cannot be empty");
            }
        }

        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value >= 0)
                    quantity = value;
                else
                    throw new ArgumentException("Quantity cannot be negative");
            }
        }

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value >= 0)
                    price = value;
                else
                    throw new ArgumentException("Price cannot be negative");
            }
        }
    }
}
