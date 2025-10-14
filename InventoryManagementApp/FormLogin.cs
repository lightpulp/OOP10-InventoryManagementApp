using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagementApp
{
    public partial class FormLogin : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Hardcoded admin (keep your existing functionality)
            if (username.ToLower() == "admin" && password == "1234")
            {
                FormDashboard formDashboard = new FormDashboard();
                formDashboard.Show();
                this.Hide();
                return;
            }

            // Check against database for staff
            Staff staff = AuthenticateStaff(username, password);

            if (staff != null)
            {
                FormPOS formPOS = new FormPOS(staff.ID); // Pass StaffID to FormPOS
                formPOS.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }

        private Staff AuthenticateStaff(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ID, Username, Name, Position FROM Staff WHERE Username = @Username AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password); // In real app, use hashed passwords!

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Staff
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        Username = reader["Username"].ToString(),
                        Name = reader["Name"].ToString(),
                        Position = reader["Position"].ToString()
                    };
                }
            }
            return null;
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            // Optional: Real-time validation or auto-complete
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow login with Enter key in password field
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }


        private void MakeButtonRounded(Button button, int cornerRadius = 20)
        {
            button.Paint += (sender, e) =>
            {
                Button btn = sender as Button;
                GraphicsPath path = new GraphicsPath();

                path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90);
                path.AddArc(btn.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90);
                path.AddArc(btn.Width - cornerRadius, btn.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90);
                path.AddArc(0, btn.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90);
                path.CloseAllFigures();

                btn.Region = new Region(path);
            };
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            MakeButtonRounded(btnLogin, 25);
        }
    }
}