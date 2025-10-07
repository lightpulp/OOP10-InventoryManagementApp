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
    public partial class AddItemForm : Form
    {
        // Properties to get the product data
        public string ProductName { get; private set; }
        public string Category { get; private set; }
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }
        public string Supplier { get; private set; }
        public DateTime DateAdded { get; private set; }
        public string ImagePath { get; private set; }

        // Track if we're in edit mode
        private bool isEditMode = false;
        private Product productToEdit;

        // Constructor for Add mode
        public AddItemForm()
        {
            InitializeComponent();
            lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            SetupForm();
        }

        // Constructor for Edit mode
        public AddItemForm(Product productToEdit)
        {
            InitializeComponent();
            this.isEditMode = true;
            this.productToEdit = productToEdit;
            SetupForm();
            PopulateFormForEdit();
        }

        private void SetupForm()
        {
            // Set image display mode
            pbxImage.SizeMode = PictureBoxSizeMode.Zoom;

            // Populate categories if not already done in designer
            if (cmbxCategory.Items.Count == 0)
            {
                cmbxCategory.Items.AddRange(new string[] {
                    "Furnishings",
                    "IT Equipment",
                    "Medical Equipment",
                    "Laboratory Equipment",
                    "Sports Equipment",
                    "Electrical Appliances"
                });
            }

            // Update UI for edit mode
            if (isEditMode)
            {
                this.Text = "Edit Product";
                btnOk.Text = "Update";
                lblDate.Text = productToEdit.DateAdded.ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                this.Text = "Add New Product";
                btnOk.Text = "Add";
                lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }

        private void PopulateFormForEdit()
        {
            if (productToEdit != null)
            {
                txtName.Text = productToEdit.Name;
                cmbxCategory.SelectedItem = productToEdit.Category;
                txtQuantity.Text = productToEdit.Quantity.ToString();
                txtPrice.Text = productToEdit.Price.ToString("F2");
                txtSupplier.Text = productToEdit.Supplier;

                if (!string.IsNullOrEmpty(productToEdit.ImagePath))
                {
                    ImagePath = productToEdit.ImagePath;
                    pbxImage.ImageLocation = ImagePath;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnOk_Click_1(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            // Save values to properties
            ProductName = txtName.Text.Trim();
            Category = cmbxCategory.SelectedItem.ToString();
            Quantity = int.Parse(txtQuantity.Text);
            Price = decimal.Parse(txtPrice.Text);
            Supplier = txtSupplier.Text.Trim();
            ImagePath = ImagePath ?? "";

            // For edit mode, keep the original date added
            // For add mode, use current date
            DateAdded = isEditMode ? productToEdit.DateAdded : DateTime.Now;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool ValidateInputs()
        {
            // Validate Name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a product name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            // Validate Category
            if (cmbxCategory.SelectedItem == null)
            {
                MessageBox.Show("Please select a category.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbxCategory.DroppedDown = true;
                return false;
            }

            // Validate Quantity
            if (!int.TryParse(txtQuantity.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Please enter a valid non-negative quantity.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            // Validate Price
            if (!decimal.TryParse(txtPrice.Text, out decimal prc) || prc < 0)
            {
                MessageBox.Show("Please enter a valid non-negative price.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            return true;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ImagePath = ofd.FileName;
                    pbxImage.ImageLocation = ImagePath;
                }
            }
        }

        private void cmbxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            // You can add any category-specific logic here if needed
        }
    }
}