using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;


namespace InventoryManagementApp
{



    public partial class FormPOS : Form


    {

        private string connectionString = ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;

        private List<OrderItem> currentOrder = new List<OrderItem>();
        private int currentStaffID;


        public FormPOS(int staffID)
        {
            InitializeComponent();
            currentStaffID = staffID;

            // Your existing initialization code
            LoadProductsByCategory("Coffee");
            SetupReceiptColumns();

            // Optional: Display staff info
            DisplayStaffInfo();
        }

        public FormPOS() : this(1) // Default to staff ID 1 if no login
        {
        }

        private void DisplayStaffInfo()
        {
            // Optional: Show who's logged in
            this.Text = $"POS - Staff #{currentStaffID}";
        }




        // MENU STRIP FOR CATEGORIES
        private void coffeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadProductsByCategory("Coffee");
        }

        private void nonCoffeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadProductsByCategory("Non-Coffee");
        }

        private void pastriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadProductsByCategory("Pastries");
        }

        private void sandwichToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadProductsByCategory("Sandwich");
        }

        private void addonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadProductsByCategory("Add-On");
        }

        private void allToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadProductsByCategory("All");
        }

        ///just for exit
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLogin formlogin = new FormLogin();
            formlogin.Show();
            this.Hide(); // Hide the current Login form
        }



        //PANEL TO DISPLAY PRODUCTS
        private void panelProductsDisplay_Paint(object sender, PaintEventArgs e)
        {

        }

        /// PRODUCT PANEL ON CLICK EVENT
        private void ProductPanel_Click(object sender, EventArgs e)
        {
            Control clickedControl = (Control)sender;

            Panel clickedPanel = clickedControl as Panel ?? clickedControl.Parent as Panel;
            if (clickedPanel == null) return;

            Product product = (Product)clickedPanel.Tag;


            // Check if product already in order
            OrderItem existingItem = currentOrder.FirstOrDefault(item => item.Product.ProductID == product.ProductID);

            if (existingItem != null)
            {
                // Increase quantity if already exists
                existingItem.Quantity++;
            }
            else
            {
                // Add new item to order
                currentOrder.Add(new OrderItem { Product = product, Quantity = 1 });
            }

            UpdateReceiptDisplay();
        }


        /// DISPLAY ITEMS ON THE RECEIPT WHEN CLICKED

        private void UpdateReceiptDisplay()
        {
            lstReceipt.Items.Clear();
            decimal grandTotal = 0;

            foreach (OrderItem item in currentOrder)
            {
                ListViewItem listItem = new ListViewItem(item.Quantity.ToString());
                listItem.SubItems.Add(item.Product.Name);
                listItem.SubItems.Add(item.Product.Price.ToString("F2"));
                listItem.SubItems.Add(item.Total.ToString("F2"));
                listItem.Tag = item; // Store for removal

                lstReceipt.Items.Add(listItem);
                grandTotal += item.Total;
            }

            // Update total label
            lblTotal.Text = $"Total: ${grandTotal:F2}";
        }

        //LISTVIEW FOR RECEIPT
        private void lstReceipt_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //REMOVE ITEM FROM RECEIPT
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstReceipt.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstReceipt.SelectedItems[0];
                OrderItem orderItem = (OrderItem)selectedItem.Tag;

                currentOrder.Remove(orderItem);
                UpdateReceiptDisplay();
            }
            else
            {
                MessageBox.Show("Please select an item to remove.");
            }
        }

        //PRINT RECEIPT
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (currentOrder.Count == 0)
            {
                MessageBox.Show("No items in the order!");
                return;
            }

            // Save to database
            SaveOrderToDatabase();

            // Show success message
            MessageBox.Show("Order saved successfully!");

            // Clear current order
            currentOrder.Clear();
            UpdateReceiptDisplay();
        }








        // SAVE ORDER TO DATABASE
        private void SaveOrderToDatabase()
        {
            decimal total = currentOrder.Sum(item => item.Total);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 1. Insert into Orders table - Use the actual StaffID
                string orderQuery = "INSERT INTO Orders (StaffID, Total) VALUES (@StaffID, @Total); SELECT SCOPE_IDENTITY();";
                SqlCommand orderCmd = new SqlCommand(orderQuery, conn);
                orderCmd.Parameters.AddWithValue("@StaffID", currentStaffID); // Use the actual staff ID
                orderCmd.Parameters.AddWithValue("@Total", total);

                int orderId = Convert.ToInt32(orderCmd.ExecuteScalar());

                // 2. Insert into OrderItems table and update inventory
                foreach (OrderItem item in currentOrder)
                {
                    string itemQuery = "INSERT INTO OrderItems (OrderID, ProductID, Quantity) VALUES (@OrderID, @ProductID, @Quantity)";
                    SqlCommand itemCmd = new SqlCommand(itemQuery, conn);
                    itemCmd.Parameters.AddWithValue("@OrderID", orderId);
                    itemCmd.Parameters.AddWithValue("@ProductID", item.Product.ProductID);
                    itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    itemCmd.ExecuteNonQuery();

                    string updateQuery = "UPDATE Products SET Quantity = Quantity - @SoldQuantity WHERE ProductID = @ProductID";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                    updateCmd.Parameters.AddWithValue("@SoldQuantity", item.Quantity);
                    updateCmd.Parameters.AddWithValue("@ProductID", item.Product.ProductID);
                    updateCmd.ExecuteNonQuery();
                }
            }
        }










        ////////////////////////////////////////////////////////////////////////////////// METHODS ////////////////////////////////////////////////////////////////////////////////////// 



        ///LOAD PRODUCTS FROM CATEGORY ON CLICK
        private void LoadProductsByCategory(string category)
        {
            // Clear existing products
            panelProductsDisplay.Controls.Clear();

            List<Product> products;

            if (category == "All")
            {
                products = GetAllProductsFromDatabase(); // Load all products
            }
            else
            {
                products = GetProductsFromDatabase(category); // Load by category
            }


            /// CREATE PRODUCT CARD 
            foreach (Product product in products)
            {
                Panel productPanel = new Panel();
                productPanel.Width = 150;
                productPanel.Height = 180;
                productPanel.BackColor = Color.White;
                productPanel.BorderStyle = BorderStyle.FixedSingle;
                productPanel.Margin = new Padding(10);
                productPanel.Cursor = Cursors.Hand;
                productPanel.Tag = product;

                // Product image
                PictureBox picBox = new PictureBox();
                picBox.Width = 120;
                picBox.Height = 100;
                picBox.Location = new Point(15, 10);
                picBox.SizeMode = PictureBoxSizeMode.Zoom;
                picBox.Image = LoadProductImage(product.ImagePath);
                picBox.Cursor = Cursors.Hand;

                // Product name label
                Label nameLabel = new Label();
                nameLabel.Text = product.Name;
                nameLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                nameLabel.Location = new Point(10, 120);
                nameLabel.Width = 130;
                nameLabel.TextAlign = ContentAlignment.MiddleCenter;
                nameLabel.Cursor = Cursors.Hand;

                // Price label
                Label priceLabel = new Label();
                priceLabel.Text = $"₱{product.Price:F2}";
                priceLabel.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                priceLabel.Location = new Point(10, 145);
                priceLabel.Width = 130;
                priceLabel.TextAlign = ContentAlignment.MiddleCenter;
                priceLabel.ForeColor = Color.Green;
                priceLabel.Cursor = Cursors.Hand;

                // Add event handlers to all child controls
                picBox.Click += ProductPanel_Click;
                nameLabel.Click += ProductPanel_Click;
                priceLabel.Click += ProductPanel_Click;
                productPanel.Click += ProductPanel_Click;

                // Add controls to panel
                productPanel.Controls.Add(picBox);
                productPanel.Controls.Add(nameLabel);
                productPanel.Controls.Add(priceLabel);

                // Add panel to flow layout
                panelProductsDisplay.Controls.Add(productPanel);
            }
        }


        // DATABASE METHODS TO GET PRODUCT FROM DATABASE

        // ALL PRODUCTS
        private List<Product> GetAllProductsFromDatabase()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products"; // No WHERE clause
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ProductID = Convert.ToInt32(reader["ProductID"]),
                        Name = reader["Name"].ToString(),
                        Category = reader["Category"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"]),
                        ImagePath = reader["ImagePath"].ToString()
                    });
                }
            }
            return products;
        }
         
        // PRODUCTS BY CATEGORY
        private List<Product> GetProductsFromDatabase(string category)
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products WHERE Category = @Category";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Category", category);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ProductID = Convert.ToInt32(reader["ProductID"]),
                        Name = reader["Name"].ToString(),
                        Category = reader["Category"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"]),
                        ImagePath = reader["ImagePath"].ToString()
                    });
                }
            }

            return products;
        }









        /// DISPLAY IMAGE IN PANELS

        private Image LoadProductImage(string imagePath)
        {
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                return Image.FromFile(imagePath);
            }
            else
            {
                return CreateDefaultImage();
            }
        }

        private Image CreateDefaultImage()
        {
            // Create a simple default image
            Bitmap defaultImage = new Bitmap(120, 100);
            using (Graphics g = Graphics.FromImage(defaultImage))
            {
                g.Clear(Color.LightGray);
                g.DrawString("No Image", new Font("Arial", 8), Brushes.Black, 35, 45);
            }
            return defaultImage;
        }




        






        private void FormPOS_Load(object sender, EventArgs e)
        {
            LoadProductsByCategory("All");

            // Setup receipt listview columns
            SetupReceiptColumns();
        }

        private void SetupReceiptColumns()
        {
            lstReceipt.View = View.Details;
            lstReceipt.FullRowSelect = true;  // This allows selecting entire row
            lstReceipt.MultiSelect = false;   // Only select one item at a time
            lstReceipt.HideSelection = false; // Keep selection visible when focus is lost

            lstReceipt.Columns.Add("Qty", 50);
            lstReceipt.Columns.Add("Name", 150);
            lstReceipt.Columns.Add("Price", 80);
            lstReceipt.Columns.Add("Total", 80);
        }

    }

    public class OrderItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Product.Price * Quantity;
    }

}
