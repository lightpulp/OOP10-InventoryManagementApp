using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagementApp
{
    public partial class AddItemForm : Form
    {

        public string ProductName { get; private set; }
        public string Category { get; private set; }
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }




        public AddItemForm()
        {
            InitializeComponent();
        }

        public AddItemForm(string name, string category, int quantity, decimal price)
        {
            InitializeComponent();

            txtName.Text = name;
            cmbxCategory.SelectedItem = category;
            txtQuantity.Text = quantity.ToString();
            txtPrice.Text = price.ToString();
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnOk_Click_1(object sender, EventArgs e)
        {
            // Validate Name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a product name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            // Validate Category
            if (cmbxCategory.SelectedItem == null)
            {
                MessageBox.Show("Please select a category.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbxCategory.DroppedDown = true; // open dropdown for convenience
                return;
            }

            // Validate Quantity
            if (!int.TryParse(txtQuantity.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Please enter a valid non-negative quantity.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return;
            }

            // Validate Price
            if (!decimal.TryParse(txtPrice.Text, out decimal prc) || prc < 0)
            {
                MessageBox.Show("Please enter a valid non-negative price.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return;
            }

            // ✅ Passed all validations
            ProductName = txtName.Text.Trim();
            Category = cmbxCategory.SelectedItem.ToString();
            Quantity = qty;
            Price = prc;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }


        private void cmbxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
