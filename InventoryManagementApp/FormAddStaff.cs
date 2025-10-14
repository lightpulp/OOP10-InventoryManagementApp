using System;
using System.Windows.Forms;

namespace InventoryManagementApp
{
    public partial class FormAddStaff : Form
    {
        public string Username { get; private set; }
        public string Password { get; private set; }
        public string StaffName { get; private set; }
        public string Position { get; private set; }
        public decimal Salary { get; private set; }
        public string ImagePath { get; private set; }

        private bool isEditMode = false;
        private Staff staffToEdit;

        public FormAddStaff()
        {
            InitializeComponent();
        }

        public FormAddStaff(Staff staffToEdit)
        {
            InitializeComponent();
            this.isEditMode = true;
            this.staffToEdit = staffToEdit;
            PopulateFormForEdit();
        }

        private void PopulateFormForEdit()
        {
            if (staffToEdit != null)
            {
                txtUsername.Text = staffToEdit.Username;
                txtPassword.Text = staffToEdit.Password;
                txtName.Text = staffToEdit.Name;
                txtPosition.Text = staffToEdit.Position;
                txtSalary.Text = staffToEdit.Salary.ToString("F2");

                if (!string.IsNullOrEmpty(staffToEdit.ImagePath))
                {
                    ImagePath = staffToEdit.ImagePath;
                    pbxImage.ImageLocation = ImagePath;
                }
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            Username = txtUsername.Text.Trim();
            Password = txtPassword.Text; // In real app, hash this!
            StaffName = txtName.Text.Trim();
            Position = txtPosition.Text.Trim();
            Salary = decimal.Parse(txtSalary.Text);
            ImagePath = ImagePath ?? "";

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter a username.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter staff name.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPosition.Text))
            {
                MessageBox.Show("Please enter position.");
                return false;
            }

            if (!decimal.TryParse(txtSalary.Text, out decimal salary) || salary < 0)
            {
                MessageBox.Show("Please enter a valid salary.");
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                ImagePath = ofd.FileName;
                pbxImage.ImageLocation = ImagePath;
            }
        }
    }
}