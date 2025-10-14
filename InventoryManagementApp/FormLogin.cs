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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            string username = txtUsername.Text.Trim().ToLower();

            if (username == "staff")
            {
                // If username is "staff", open FormPOS
                FormPOS formPOS = new FormPOS();
                formPOS.Show();
                this.Hide(); // Hide the current Login form
            }
            else if (username == "admin")
            {
                // If username is "admin", open Form1
                FormDashboard formDashboard = new FormDashboard();
                formDashboard.Show();
                this.Hide(); // Hide the current Login form
            }
            else
            {
                // Optional: Handle invalid input (e.g., show an error message)
                MessageBox.Show("Invalid username.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Clear(); // Clear the textbox for a new attempt
                txtUsername.Focus(); // Put the cursor back in the textbox
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
