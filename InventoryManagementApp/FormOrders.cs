using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace InventoryManagementApp
{
    public partial class FormOrders : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;

        public FormOrders()
        {
            InitializeComponent();

            // Setup ListView columns
            listOrders.View = View.Details;
            listOrders.FullRowSelect = true;
            listOrders.GridLines = true;

            listOrders.Columns.Add("ID", 50);
            listOrders.Columns.Add("StaffID", 80);
            listOrders.Columns.Add("Total", 100);
            listOrders.Columns.Add("OrderDate", 150);

            listOrders.DoubleClick += listOrders_DoubleClick;


            listOrders.MakeRounded(20);
            txtSearch.MakeRounded(20);

            UpdateOrdersListView();


        }

        private void FormOrders_Load(object sender, EventArgs e)
        {
            UpdateOrdersListView();
        }

        // UPDATE LISTVIEW WITH ORDERS
        private void UpdateOrdersListView()
        {
            listOrders.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ID, StaffID, Total, OrderDate FROM Orders ORDER BY ID DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var item = new ListViewItem(reader["ID"].ToString());
                    item.SubItems.Add(reader["StaffID"].ToString());
                    item.SubItems.Add(Convert.ToDecimal(reader["Total"]).ToString("F2"));
                    item.SubItems.Add(Convert.ToDateTime(reader["OrderDate"]).ToString("yyyy-MM-dd HH:mm"));

                    listOrders.Items.Add(item);
                }
            }
        }

        // SEARCH ORDERS
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                UpdateOrdersListView();
                return;
            }

            SearchOrders(searchText);
        }

        private void SearchOrders(string searchText)
        {
            listOrders.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT ID, StaffID, Total, OrderDate 
                         FROM Orders 
                         WHERE ID LIKE @SearchText OR StaffID LIKE @SearchText";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchText", $"%{searchText}%");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var item = new ListViewItem(reader["ID"].ToString());
                    item.SubItems.Add(reader["StaffID"].ToString());
                    item.SubItems.Add(Convert.ToDecimal(reader["Total"]).ToString("F2"));
                    item.SubItems.Add(Convert.ToDateTime(reader["OrderDate"]).ToString("yyyy-MM-dd HH:mm"));

                    listOrders.Items.Add(item);
                }
            }
        }

        // DELETE ORDER
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listOrders.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select one or more orders to delete.");
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete {listOrders.SelectedItems.Count} order(s)?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    foreach (ListViewItem lvItem in listOrders.SelectedItems)
                    {
                        int orderId = int.Parse(lvItem.Text);

                        // First delete order items
                        string deleteItemsQuery = "DELETE FROM OrderItems WHERE OrderID = @OrderID";
                        SqlCommand itemsCmd = new SqlCommand(deleteItemsQuery, conn);
                        itemsCmd.Parameters.AddWithValue("@OrderID", orderId);
                        itemsCmd.ExecuteNonQuery();

                        // Then delete the order
                        string deleteOrderQuery = "DELETE FROM Orders WHERE ID = @OrderID";
                        SqlCommand orderCmd = new SqlCommand(deleteOrderQuery, conn);
                        orderCmd.Parameters.AddWithValue("@OrderID", orderId);
                        orderCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Orders deleted successfully!");
                UpdateOrdersListView();
            }
        }

        // LISTVIEW SELECTION
        private void listOrders_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Optional: Show order details when selected
            if (listOrders.SelectedItems.Count > 0)
            {
                // You can add code here to show order items in another listview
                // or display in a messagebox
            }
        }

        private void listOrders_DoubleClick(object sender, EventArgs e)
        {
            if (listOrders.SelectedItems.Count > 0)
            {
                int orderId = int.Parse(listOrders.SelectedItems[0].Text);
                ShowOrderDetails(orderId);
            }
        }


        private void ShowOrderDetails(int orderId)
        {
            StringBuilder orderDetails = new StringBuilder();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Get order header
                string orderQuery = "SELECT * FROM Orders WHERE ID = @OrderID";
                SqlCommand orderCmd = new SqlCommand(orderQuery, conn);
                orderCmd.Parameters.AddWithValue("@OrderID", orderId);

                SqlDataReader orderReader = orderCmd.ExecuteReader();
                if (orderReader.Read())
                {
                    orderDetails.AppendLine($"ORDER #: {orderReader["ID"]}");
                    orderDetails.AppendLine($"STAFF ID: {orderReader["StaffID"]}");
                    orderDetails.AppendLine($"DATE: {Convert.ToDateTime(orderReader["OrderDate"]):yyyy-MM-dd HH:mm}");
                    orderDetails.AppendLine($"TOTAL: ${Convert.ToDecimal(orderReader["Total"]):F2}");
                    orderDetails.AppendLine();
                    orderDetails.AppendLine("ITEMS:");
                    orderDetails.AppendLine("----------------------------");
                }
                orderReader.Close();

                // Get order items
                string itemsQuery = @"
            SELECT p.Name, oi.Quantity, p.Price, (oi.Quantity * p.Price) as ItemTotal
            FROM OrderItems oi
            INNER JOIN Products p ON oi.ProductID = p.ProductID
            WHERE oi.OrderID = @OrderID";

                SqlCommand itemsCmd = new SqlCommand(itemsQuery, conn);
                itemsCmd.Parameters.AddWithValue("@OrderID", orderId);

                SqlDataReader itemsReader = itemsCmd.ExecuteReader();
                while (itemsReader.Read())
                {
                    orderDetails.AppendLine(
                        $"{itemsReader["Quantity"]}x {itemsReader["Name"]} - " +
                        $"${Convert.ToDecimal(itemsReader["Price"]):F2} each = " +
                        $"${Convert.ToDecimal(itemsReader["ItemTotal"]):F2}");
                }
                itemsReader.Close();
            }

            MessageBox.Show(orderDetails.ToString(), "Order Details",
                           MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        /// MENU NAVIGATION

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

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
            this.Hide();
        }

        private void sTAFFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormStaff formStaff = new FormStaff();
            formStaff.Show();
            this.Hide();
        }
    }
}