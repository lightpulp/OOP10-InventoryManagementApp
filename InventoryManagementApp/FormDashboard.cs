using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Linq;
using System.Text;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms;
namespace InventoryManagementApp
{
    public partial class FormDashboard : Form
    {

        private string connectionString = ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;


        public FormDashboard()
        {
            InitializeComponent();
        }
        private void FormDashboard_Load(object sender, EventArgs e)
        {
            panel1.MakeRounded(20);
            panel2.MakeRounded(20);
            panel3.MakeRounded(20);
            panel4.MakeRounded(20);
            panel5.MakeRounded(20);
            panel6.MakeRounded(20);
            panel7.MakeRounded(20);
            panel8.MakeRounded(20); 
            panel9.MakeRounded(20);
            panel10.MakeRounded(20);
            panel11.MakeRounded(20);
            panel12.MakeRounded(20);

            btnSeeAll.MakeRounded(10);

            chartStockDistribution.MakeRounded(20);
            chartTopSelling.MakeRounded(20);
            chartMonthSale.MakeRounded(20);
            LoadDashboardData();
        }
        private void LoadDashboardData()
        {
            LoadTotalSaleToday();
            LoadTotalOrdersToday();
            LoadTopSellingProducts();
            LoadTotalCounts();
            LoadLowStocks();
            LoadCategoryDistribution();
            LoadTopStaff();
            LoadSalesByCategory();
        }

        private void LoadTotalSaleToday()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ISNULL(SUM(Total), 0) FROM Orders WHERE CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                decimal total = Convert.ToDecimal(cmd.ExecuteScalar());
                lblTotalSaleToday.Text = $"${total:F2}";
            }
        }

        private void LoadTotalOrdersToday()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Orders WHERE CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                lblTotalOrderToday.Text = count.ToString();
            }
        }

        private void LoadTopSellingProducts()
        {
            chartTopSelling.Series.Clear();
            var series = chartTopSelling.Series.Add("Sales");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT TOP 5 p.Name, SUM(oi.Quantity) as TotalSold
                    FROM OrderItems oi
                    INNER JOIN Products p ON oi.ProductID = p.ProductID
                    INNER JOIN Orders o ON oi.OrderID = o.ID
                    WHERE MONTH(o.OrderDate) = MONTH(GETDATE()) AND YEAR(o.OrderDate) = YEAR(GETDATE())
                    GROUP BY p.Name
                    ORDER BY TotalSold DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    series.Points.AddXY(reader["Name"].ToString(), Convert.ToInt32(reader["TotalSold"]));
                }
            }
        }

        private void LoadTotalCounts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Total Products
                string productQuery = "SELECT COUNT(*) FROM Products";
                SqlCommand productCmd = new SqlCommand(productQuery, conn);

                // Total Orders This Month
                string orderQuery = "SELECT COUNT(*) FROM Orders WHERE MONTH(OrderDate) = MONTH(GETDATE()) AND YEAR(OrderDate) = YEAR(GETDATE())";
                SqlCommand orderCmd = new SqlCommand(orderQuery, conn);

                conn.Open();
                lblTotalItems.Text = productCmd.ExecuteScalar().ToString();
                lblTotalOrders.Text = orderCmd.ExecuteScalar().ToString();
            }
        }

        private void LoadLowStocks()
        {
            Label[] lowStockLabels = { lblLowStock1, lblLowStock2, lblLowStock3, lblLowStock4, lblLowStock5 };

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP 5 Name, Quantity FROM Products WHERE Quantity <= 20 ORDER BY Quantity ASC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                int index = 0;
                while (reader.Read() && index < 5)
                {
                    lowStockLabels[index].Text = $"{reader["Name"]} - {reader["Quantity"]} left";
                    index++;
                }

                // Clear remaining labels
                for (int i = index; i < 5; i++)
                {
                    lowStockLabels[i].Text = "---";
                }
            }
        }

        private void LoadCategoryDistribution()
        {
            chartStockDistribution.Series.Clear();
            var series = chartStockDistribution.Series.Add("Stock");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Category, COUNT(*) as Count FROM Products GROUP BY Category";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    series.Points.AddXY(reader["Category"].ToString(), Convert.ToInt32(reader["Count"]));
                }
            }
        }

        private void LoadTopStaff()
        {
            Label[] staffLabels = { lblTopStaff1, lblTopStaff2, lblTopStaff3 };

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT TOP 3 
                s.Name, 
                s.Position,
                SUM(o.Total) as TotalSales 
            FROM Orders o
            INNER JOIN Staff s ON o.StaffID = s.ID
            GROUP BY s.Name, s.Position
            ORDER BY TotalSales DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                int index = 0;
                while (reader.Read() && index < 3)
                {
                    string staffName = reader["Name"].ToString();
                    string position = reader["Position"].ToString();
                    decimal totalSales = Convert.ToDecimal(reader["TotalSales"]);

                    staffLabels[index].Text = $"{staffName} ({position}): ₱{totalSales:F2}";
                    index++;
                }

                // Clear remaining labels
                for (int i = index; i < 3; i++)
                {
                    staffLabels[i].Text = "---";
                }
            }
        }

        private void LoadSalesByCategory()
        {
            chartMonthSale.Series.Clear();
            var series = chartMonthSale.Series.Add("Sales");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT p.Category, SUM(oi.Quantity * p.Price) as CategorySales
                    FROM OrderItems oi
                    INNER JOIN Products p ON oi.ProductID = p.ProductID
                    INNER JOIN Orders o ON oi.OrderID = o.ID
                    WHERE MONTH(o.OrderDate) = MONTH(GETDATE()) AND YEAR(o.OrderDate) = YEAR(GETDATE())
                    GROUP BY p.Category";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    series.Points.AddXY(reader["Category"].ToString(), Convert.ToDecimal(reader["CategorySales"]));
                }
            }
        }


        private void btnSeeAll_Click(object sender, EventArgs e)
        {
            StringBuilder lowStockItems = new StringBuilder();
            lowStockItems.AppendLine("LOW STOCK ITEMS (Below 20):");
            lowStockItems.AppendLine("---------------------------");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, Quantity FROM Products WHERE Quantity <= 20 ORDER BY Quantity ASC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lowStockItems.AppendLine($"{reader["Name"]} - {reader["Quantity"]} left");
                }

                if (!reader.HasRows)
                {
                    lowStockItems.AppendLine("No low stock items!");
                }
            }

            MessageBox.Show(lowStockItems.ToString(), "All Low Stock Items",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }










        // MENU STRIP NAVIGATION
        private void iNVENTORYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInventory formInventory = new FormInventory();
            formInventory.Show();
            this.Hide(); 
        }

        private void dASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDashboard formDashboard = new FormDashboard();
            formDashboard.Show();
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


    public static class ControlExtensions
    {
        public static void MakeRounded(this Control control, int cornerRadius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90);
            path.AddArc(control.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90);
            path.AddArc(control.Width - cornerRadius, control.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90);
            path.AddArc(0, control.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90);
            path.CloseAllFigures();

            control.Region = new Region(path);
        }
    }
}
