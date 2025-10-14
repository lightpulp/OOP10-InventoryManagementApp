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
using System.IO;

namespace InventoryManagementApp
{
    public partial class FormStaff : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;
        private ImageList staffImages = new ImageList();

        public FormStaff()
        {
            InitializeComponent();

            // Setup ListView with larger rows for images
            listStaff.View = View.Details;
            listStaff.FullRowSelect = true;
            listStaff.GridLines = true;

            // Setup image list for staff photos
            staffImages.ImageSize = new Size(60, 60); // Larger images
            staffImages.ColorDepth = ColorDepth.Depth32Bit;
            listStaff.SmallImageList = staffImages;

            // Add columns
            listStaff.Columns.Add("Image", 70);
            listStaff.Columns.Add("ID", 50);
            listStaff.Columns.Add("Username", 100);
            listStaff.Columns.Add("Name", 150);
            listStaff.Columns.Add("Position", 120);
            listStaff.Columns.Add("Salary", 100);

            // Make rows taller
            listStaff.OwnerDraw = true;
            listStaff.DrawItem += ListStaff_DrawItem;
            listStaff.DrawSubItem += ListStaff_DrawSubItem;
            listStaff.DrawColumnHeader += ListStaff_DrawColumnHeader;

            UpdateStaffListView();
        }

        private void ListStaff_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = true;
        }

        private void ListStaff_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            e.DrawDefault = true;
        }

        private void ListStaff_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            e.DrawDefault = true;
        }

        private void UpdateStaffListView()
        {
            listStaff.Items.Clear();
            staffImages.Images.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ID, Username, Password, Name, Position, Salary, ImagePath FROM Staff ORDER BY ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                int imageIndex = 0;
                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem();

                    // Load staff image or use default
                    string imagePath = reader["ImagePath"].ToString();
                    Image staffImage = LoadStaffImage(imagePath);
                    staffImages.Images.Add(staffImage);
                    item.ImageIndex = imageIndex;
                    imageIndex++;

                    item.SubItems.Add(reader["ID"].ToString());
                    item.SubItems.Add(reader["Username"].ToString());
                    item.SubItems.Add(reader["Name"].ToString());
                    item.SubItems.Add(reader["Position"].ToString());
                    item.SubItems.Add($"₱{Convert.ToDecimal(reader["Salary"]):F2}");

                    item.Tag = new Staff
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        Username = reader["Username"].ToString(),
                        Password = reader["Password"].ToString(),
                        Name = reader["Name"].ToString(),
                        Position = reader["Position"].ToString(),
                        Salary = Convert.ToDecimal(reader["Salary"]),
                        ImagePath = imagePath
                    };

                    listStaff.Items.Add(item);
                }
            }
        }

        private Image LoadStaffImage(string imagePath)
        {
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                return Image.FromFile(imagePath);
            }
            else
            {
                // Create default avatar image
                Bitmap defaultImage = new Bitmap(60, 60);
                using (Graphics g = Graphics.FromImage(defaultImage))
                {
                    g.Clear(Color.LightGray);
                    g.DrawString("No Image", new Font("Arial", 8), Brushes.Black, 15, 25);
                }
                return defaultImage;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                UpdateStaffListView();
                return;
            }

            SearchStaff(searchText);
        }

        private void SearchStaff(string searchText)
        {
            listStaff.Items.Clear();
            staffImages.Images.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT ID, Username, Password, Name, Position, Salary, ImagePath 
                         FROM Staff 
                         WHERE Name LIKE @SearchText OR Username LIKE @SearchText OR Position LIKE @SearchText
                         ORDER BY ID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchText", $"%{searchText}%");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                int imageIndex = 0;
                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem();

                    string imagePath = reader["ImagePath"].ToString();
                    Image staffImage = LoadStaffImage(imagePath);
                    staffImages.Images.Add(staffImage);
                    item.ImageIndex = imageIndex;
                    imageIndex++;

                    item.SubItems.Add(reader["ID"].ToString());
                    item.SubItems.Add(reader["Username"].ToString());
                    item.SubItems.Add(reader["Name"].ToString());
                    item.SubItems.Add(reader["Position"].ToString());
                    item.SubItems.Add($"₱{Convert.ToDecimal(reader["Salary"]):F2}");

                    item.Tag = new Staff
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        Username = reader["Username"].ToString(),
                        Password = reader["Password"].ToString(),
                        Name = reader["Name"].ToString(),
                        Position = reader["Position"].ToString(),
                        Salary = Convert.ToDecimal(reader["Salary"]),
                        ImagePath = imagePath
                    };

                    listStaff.Items.Add(item);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var addForm = new FormAddStaff())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = @"INSERT INTO Staff 
                                 (Username, Password, Name, Position, Salary, ImagePath)
                                 VALUES (@Username, @Password, @Name, @Position, @Salary, @ImagePath)";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Username", addForm.Username);
                        cmd.Parameters.AddWithValue("@Password", addForm.Password); // In real app, hash this!
                        cmd.Parameters.AddWithValue("@Name", addForm.StaffName);
                        cmd.Parameters.AddWithValue("@Position", addForm.Position);
                        cmd.Parameters.AddWithValue("@Salary", addForm.Salary);
                        cmd.Parameters.AddWithValue("@ImagePath", addForm.ImagePath ?? "");

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Staff added successfully!");
                    UpdateStaffListView();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listStaff.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select a staff member to edit.");
                return;
            }

            ListViewItem selectedItem = listStaff.SelectedItems[0];
            Staff staffToEdit = (Staff)selectedItem.Tag;

            using (var editForm = new FormAddStaff(staffToEdit))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = @"UPDATE Staff 
                                 SET Username = @Username, Password = @Password, Name = @Name, 
                                     Position = @Position, Salary = @Salary, ImagePath = @ImagePath
                                 WHERE ID = @StaffID";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@StaffID", staffToEdit.ID);
                        cmd.Parameters.AddWithValue("@Username", editForm.Username);
                        cmd.Parameters.AddWithValue("@Password", editForm.Password);
                        cmd.Parameters.AddWithValue("@Name", editForm.StaffName);
                        cmd.Parameters.AddWithValue("@Position", editForm.Position);
                        cmd.Parameters.AddWithValue("@Salary", editForm.Salary);
                        cmd.Parameters.AddWithValue("@ImagePath", editForm.ImagePath ?? "");

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Staff updated successfully!");
                            UpdateStaffListView();
                        }
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listStaff.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select one or more staff members to delete.");
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete {listStaff.SelectedItems.Count} staff member(s)?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    foreach (ListViewItem lvItem in listStaff.SelectedItems)
                    {
                        int staffId = int.Parse(lvItem.SubItems[1].Text); // Get ID from second column

                        string query = "DELETE FROM Staff WHERE ID = @StaffID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@StaffID", staffId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Staff members deleted successfully!");
                UpdateStaffListView();
            }
        }

        private void listStaff_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Optional: Show staff details when selected
        }




        private void dASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDashboard formDashboard = new FormDashboard();
            formDashboard.Show();
            this.Hide();
        }

        private void iNVENTORYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInventory formInventory = new FormInventory();
            formInventory.Show();
            this.Hide();
        }

        private void oRDERSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormOrders formOrders = new FormOrders();
            formOrders.Show();
            this.Hide();
        }

        private void sTAFFToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLogin formlogin = new FormLogin();
            formlogin.Show();
            this.Hide();
        }
    }

    // Staff class
    public class Staff
    {
        public int ID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public string ImagePath { get; set; }
    }
}