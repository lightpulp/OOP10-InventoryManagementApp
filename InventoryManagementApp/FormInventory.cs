using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace InventoryManagementApp
{
    public partial class FormInventory : Form
    {
        private List<Product> products = new List<Product>();
        private string connectionString = ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;

        public FormInventory()
        {
            InitializeComponent();

            // Setup ListView columns
            listItems.View = View.Details;
            listItems.FullRowSelect = true;
            listItems.GridLines = true;

            listItems.Columns.Add("ID", 50);
            listItems.Columns.Add("Name", 155);
            listItems.Columns.Add("Category", 175);
            listItems.Columns.Add("Quantity", 75);
            listItems.Columns.Add("Price", 115);
            listItems.Columns.Add("Supplier", 115);
            listItems.Columns.Add("Date Added", 115);
            listItems.Columns.Add("Image Path", 115);

            listItems.MakeRounded(20);
            txtSearch.MakeRounded(20);

            UpdateListView();

            // FOR DOUBLE CLICKS ON LIST VIEW
            listItems.DoubleClick += listItems_DoubleClick;
        }

        ///////////////////// BUTTONS /////////////////////////

        /// ADD ITEM
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var addForm = new FormAddItem())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = @"INSERT INTO Products 
                                 (Name, Category, Quantity, Price, Supplier, DateAdded, ImagePath)
                                 VALUES (@Name, @Category, @Quantity, @Price, @Supplier, @DateAdded, @ImagePath)";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Name", addForm.ProductName);
                        cmd.Parameters.AddWithValue("@Category", addForm.Category);
                        cmd.Parameters.AddWithValue("@Quantity", addForm.Quantity);
                        cmd.Parameters.AddWithValue("@Price", addForm.Price);
                        cmd.Parameters.AddWithValue("@Supplier", addForm.Supplier);
                        cmd.Parameters.AddWithValue("@DateAdded", addForm.DateAdded);
                        cmd.Parameters.AddWithValue("@ImagePath", addForm.ImagePath ?? "");

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Product added successfully!");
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

            ListViewItem selectedItem = listItems.SelectedItems[0];
            int productId = int.Parse(selectedItem.Text); // Get ProductID from first column

            // Get product details from database
            Product productToEdit = GetProductById(productId);

            if (productToEdit != null)
            {
                using (var editForm = new FormAddItem(productToEdit))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        // Update product in database
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            string query = @"UPDATE Products 
                                     SET Name = @Name, Category = @Category, Quantity = @Quantity, 
                                         Price = @Price, Supplier = @Supplier, ImagePath = @ImagePath
                                     WHERE ProductID = @ProductID";

                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@ProductID", productId);
                            cmd.Parameters.AddWithValue("@Name", editForm.ProductName);
                            cmd.Parameters.AddWithValue("@Category", editForm.Category);
                            cmd.Parameters.AddWithValue("@Quantity", editForm.Quantity);
                            cmd.Parameters.AddWithValue("@Price", editForm.Price);
                            cmd.Parameters.AddWithValue("@Supplier", editForm.Supplier);
                            cmd.Parameters.AddWithValue("@ImagePath", editForm.ImagePath ?? "");

                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Product updated successfully!");
                                UpdateListView();
                            }
                        }
                    }
                }
            }
        }

        private Product GetProductById(int productId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products WHERE ProductID = @ProductID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Product
                    {
                        Name = reader["Name"].ToString(),
                        Category = reader["Category"].ToString(),
                        Quantity = Convert.ToInt32(reader["Quantity"]),
                        Price = Convert.ToDecimal(reader["Price"]),
                        Supplier = reader["Supplier"].ToString(),
                        DateAdded = Convert.ToDateTime(reader["DateAdded"]),
                        ImagePath = reader["ImagePath"].ToString()
                    };
                }
            }
            return null;
        }

        /// SEARCH - Fixed to work with database
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                UpdateListView(); // Show all if search is empty
                return;
            }

            SearchProducts(searchText);
        }

        private void SearchProducts(string searchText)
        {
            listItems.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT ProductID, Name, Category, Quantity, Price, Supplier, DateAdded, ImagePath 
                         FROM Products 
                         WHERE Name LIKE @SearchText OR Category LIKE @SearchText OR Supplier LIKE @SearchText";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchText", $"%{searchText}%");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var item = new ListViewItem(reader["ProductID"].ToString());
                    item.SubItems.Add(reader["Name"].ToString());
                    item.SubItems.Add(reader["Category"].ToString());
                    item.SubItems.Add(reader["Quantity"].ToString());
                    item.SubItems.Add(Convert.ToDecimal(reader["Price"]).ToString("F2"));
                    item.SubItems.Add(reader["Supplier"].ToString());
                    item.SubItems.Add(Convert.ToDateTime(reader["DateAdded"]).ToString("yyyy-MM-dd"));
                    item.SubItems.Add(reader["ImagePath"].ToString());

                    listItems.Items.Add(item);
                }
            }
        }

        /// DELETE - Fixed to work with database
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
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    foreach (ListViewItem lvItem in listItems.SelectedItems)
                    {
                        int productId = int.Parse(lvItem.Text); // Get ProductID from first column

                        string query = "DELETE FROM Products WHERE ProductID = @ProductID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Products deleted successfully!");
                UpdateListView();
            }
        }

        ///////////////////// LIST VIEW /////////////////////////

        private void UpdateListView()
        {
            listItems.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ProductID, Name, Category, Quantity, Price, Supplier, DateAdded, ImagePath FROM Products ORDER BY ProductID";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var item = new ListViewItem(reader["ProductID"].ToString());
                    item.SubItems.Add(reader["Name"].ToString());
                    item.SubItems.Add(reader["Category"].ToString());
                    item.SubItems.Add(reader["Quantity"].ToString());
                    item.SubItems.Add(Convert.ToDecimal(reader["Price"]).ToString("F2"));
                    item.SubItems.Add(reader["Supplier"].ToString());
                    item.SubItems.Add(Convert.ToDateTime(reader["DateAdded"]).ToString("yyyy-MM-dd"));
                    item.SubItems.Add(reader["ImagePath"].ToString());

                    listItems.Items.Add(item);
                }
            }
        }

        private void listItems_DoubleClick(object sender, EventArgs e)
        {
            btnEdit_Click(sender, e);
        }

        // Real-time search as user types
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                UpdateListView(); // Reload all products when search box is cleared
                return;
            }

            // Optional: Add a small delay for real-time search to avoid too many DB queries
            SearchProducts(searchText);
        }

        // Other existing methods...
        private void listItems_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }


        private void dASHBOARDToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormDashboard formDashboard = new FormDashboard();
            formDashboard.Show();
            this.Hide();
        }

        private void iNVENTORYToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormInventory formInventory = new FormInventory();
            formInventory.Show();
            this.Hide();
        }

        private void oRDERSToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormOrders formOrders = new FormOrders();
            formOrders.Show();
            this.Hide();
        }

        private void logoutToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormLogin formlogin = new FormLogin();
            formlogin.Show();
            this.Hide();
        }

        private void sTAFFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormStaff formStaff= new FormStaff();
            formStaff.Show();
            this.Hide();
        }
    }
}