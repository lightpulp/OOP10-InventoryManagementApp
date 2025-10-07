using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagementApp
{
    public partial class Form1 : Form
    {

        private List<Product> products = new List<Product>();

        public Form1()
        {
            InitializeComponent();


            // Setup ListView columns
            listItems.View = View.Details;
            listItems.FullRowSelect = true;
            listItems.GridLines = true;

            listItems.Columns.Add("", 50);
            listItems.Columns.Add("Name", 155);
            listItems.Columns.Add("Category", 175);
            listItems.Columns.Add("Quantity", 75);
            listItems.Columns.Add("Price", 115);




            //// AUTO POPULATE ////
            products.Add(new Product("Chair", "Furnishings", 30, 500m));
            products.Add(new Product("Table", "Furnishings", 15, 1200m));
            products.Add(new Product("Desktop Computer", "IT Equipment", 10, 25000m));
            products.Add(new Product("Printer", "IT Equipment", 5, 8000m));
            products.Add(new Product("Stethoscope", "Medical Equipment", 8, 1500m));
            products.Add(new Product("First Aid Kit", "Medical Equipment", 12, 700m));
            products.Add(new Product("Microscope", "Laboratory Equipment", 6, 9000m));
            products.Add(new Product("Test Tubes", "Laboratory Equipment", 100, 15m));
            products.Add(new Product("Basketball", "Sports Equipment", 20, 600m));
            products.Add(new Product("Gym Mat", "Sports Equipment", 10, 2000m));
            products.Add(new Product("Electric Fan", "Electrical Appliances", 25, 1800m));
            products.Add(new Product("Air Conditioner", "Electrical Appliances", 4, 35000m));

            products.Add(new Product("Bookshelf", "Furnishings", 12, 3000m));
            products.Add(new Product("Laptop", "IT Equipment", 8, 42000m));
            products.Add(new Product("Blood Pressure Monitor", "Medical Equipment", 10, 2200m));
            products.Add(new Product("Beakers Set", "Laboratory Equipment", 40, 600m));
            products.Add(new Product("Volleyball", "Sports Equipment", 18, 550m));
            products.Add(new Product("Refrigerator", "Electrical Appliances", 5, 28000m));
            products.Add(new Product("Cabinet", "Furnishings", 7, 4500m));
            products.Add(new Product("Router", "IT Equipment", 14, 3500m));
            products.Add(new Product("Thermometer", "Medical Equipment", 30, 350m));
            products.Add(new Product("Centrifuge", "Laboratory Equipment", 2, 28000m));
            products.Add(new Product("Tennis Racket", "Sports Equipment", 12, 2200m));
            products.Add(new Product("Rice Cooker", "Electrical Appliances", 20, 1200m));
            products.Add(new Product("Office Sofa", "Furnishings", 3, 12000m));
            products.Add(new Product("Projector", "IT Equipment", 6, 15000m));
            products.Add(new Product("Surgical Gloves Box", "Medical Equipment", 50, 500m));
            products.Add(new Product("Bunsen Burner", "Laboratory Equipment", 15, 1200m));
            products.Add(new Product("Soccer Ball", "Sports Equipment", 15, 700m));
            products.Add(new Product("Electric Kettle", "Electrical Appliances", 18, 900m));
            products.Add(new Product("Whiteboard", "Furnishings", 9, 2500m));
            products.Add(new Product("External Hard Drive", "IT Equipment", 20, 4000m));
            products.Add(new Product("Defibrillator", "Medical Equipment", 2, 75000m));
            products.Add(new Product("Safety Goggles", "Laboratory Equipment", 25, 300m));
            products.Add(new Product("Badminton Set", "Sports Equipment", 10, 1500m));
            products.Add(new Product("Washing Machine", "Electrical Appliances", 3, 22000m));





            UpdateListView();


            // FOR DOUBLE CLICKS ON LIST VIEW
            listItems.DoubleClick += listItems_DoubleClick;
        }






        ///////////////////// BUTTONS /////////////////////////

        /// ADD ITEM
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddItemForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    Product p = new Product(addForm.ProductName, addForm.Category, addForm.Quantity, addForm.Price);
                    products.Add(p);
                    UpdateListView();
                }
            }
        }

        /// EDIT ITEM

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listItems.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select a product to edit.");
                return;
            }

            if (listItems.SelectedItems.Count > 1)
            {
                MessageBox.Show("Please select only one product to edit.");
                return;
            }

            Product selectedProduct = (Product)listItems.SelectedItems[0].Tag;

            using (var editForm = new AddItemForm(
                selectedProduct.Name,
                selectedProduct.Category,
                selectedProduct.Quantity,
                selectedProduct.Price))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    selectedProduct.Name = editForm.ProductName;
                    selectedProduct.Category = editForm.Category;
                    selectedProduct.Quantity = editForm.Quantity;
                    selectedProduct.Price = editForm.Price;

                    UpdateListView();
                }
            }
        }



        /// SEARCH
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();
            var filteredProducts = products
                .Where(p =>
                    p.Name.ToLower().Contains(searchText) ||
                    p.Category.ToLower().Contains(searchText))
                .ToList();

            listItems.Items.Clear();
            int id = 1;
            foreach (var product in filteredProducts)
            {
                var item = new ListViewItem(id.ToString());
                item.SubItems.Add(product.Name);
                item.SubItems.Add(product.Category);
                item.SubItems.Add(product.Quantity.ToString());
                item.SubItems.Add(product.Price.ToString("F2"));

                item.Tag = product;


                listItems.Items.Add(item);
                id++;
            }
        }

        /// DELETE

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listItems.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select one or more products to delete.");
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete {listItems.SelectedItems.Count} product(s)?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                foreach (ListViewItem lvItem in listItems.SelectedItems)
                {
                    Product prod = (Product)lvItem.Tag;
                    products.Remove(prod); // ✅ removes the correct one
                }

                UpdateListView();
            }

        }



        ///////////////////// LIST VIEW /////////////////////////

        private void UpdateListView()
        {
            listItems.Items.Clear();
            int id = 1;
            foreach (var product in products)
            {
                var item = new ListViewItem(id.ToString());
                item.SubItems.Add(product.Name);
                item.SubItems.Add(product.Category);
                item.SubItems.Add(product.Quantity.ToString());
                item.SubItems.Add(product.Price.ToString("F2"));

                item.Tag = product;


                listItems.Items.Add(item);
                id++;
            }
        }

        private void listItems_DoubleClick(object sender, EventArgs e)
        {
            btnEdit_Click(sender, e);
        }

        private void listItems_SelectedIndexChanged(object sender, EventArgs e)
        {

        }




        /// CANT REMOVE, HAS REFERENCES


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(query))
            {
                // Reload all products when search box is cleared
                UpdateListView();
                return;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        /// 
    }
}
