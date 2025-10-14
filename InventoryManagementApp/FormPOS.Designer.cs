namespace InventoryManagementApp
{
    partial class FormPOS
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menu = new System.Windows.Forms.MenuStrip();
            this.allToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.coffeeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nonCoffeeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pastriesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sandwichToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.panelProductsDisplay = new System.Windows.Forms.FlowLayoutPanel();
            this.lstReceipt = new System.Windows.Forms.ListView();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.menu.SuspendLayout();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.AutoSize = false;
            this.menu.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.menu.Dock = System.Windows.Forms.DockStyle.Left;
            this.menu.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.allToolStripMenuItem,
            this.coffeeToolStripMenuItem,
            this.nonCoffeeToolStripMenuItem,
            this.pastriesToolStripMenuItem,
            this.sandwichToolStripMenuItem,
            this.addonToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(155, 461);
            this.menu.TabIndex = 14;
            this.menu.Text = "menuStrip";
            // 
            // allToolStripMenuItem
            // 
            this.allToolStripMenuItem.Name = "allToolStripMenuItem";
            this.allToolStripMenuItem.Size = new System.Drawing.Size(148, 18);
            this.allToolStripMenuItem.Text = "All Items";
            this.allToolStripMenuItem.Click += new System.EventHandler(this.allToolStripMenuItem_Click);
            // 
            // coffeeToolStripMenuItem
            // 
            this.coffeeToolStripMenuItem.Name = "coffeeToolStripMenuItem";
            this.coffeeToolStripMenuItem.Size = new System.Drawing.Size(148, 18);
            this.coffeeToolStripMenuItem.Text = "Coffee Drinks";
            this.coffeeToolStripMenuItem.Click += new System.EventHandler(this.coffeeToolStripMenuItem_Click);
            // 
            // nonCoffeeToolStripMenuItem
            // 
            this.nonCoffeeToolStripMenuItem.Name = "nonCoffeeToolStripMenuItem";
            this.nonCoffeeToolStripMenuItem.Size = new System.Drawing.Size(148, 18);
            this.nonCoffeeToolStripMenuItem.Text = "Non - Coffee Drinks";
            this.nonCoffeeToolStripMenuItem.Click += new System.EventHandler(this.nonCoffeeToolStripMenuItem_Click);
            // 
            // pastriesToolStripMenuItem
            // 
            this.pastriesToolStripMenuItem.Name = "pastriesToolStripMenuItem";
            this.pastriesToolStripMenuItem.Size = new System.Drawing.Size(148, 18);
            this.pastriesToolStripMenuItem.Text = "Pastries / Snacks";
            this.pastriesToolStripMenuItem.Click += new System.EventHandler(this.pastriesToolStripMenuItem_Click);
            // 
            // sandwichToolStripMenuItem
            // 
            this.sandwichToolStripMenuItem.Name = "sandwichToolStripMenuItem";
            this.sandwichToolStripMenuItem.Size = new System.Drawing.Size(148, 18);
            this.sandwichToolStripMenuItem.Text = "Sandwiches";
            this.sandwichToolStripMenuItem.Click += new System.EventHandler(this.sandwichToolStripMenuItem_Click);
            // 
            // addonToolStripMenuItem
            // 
            this.addonToolStripMenuItem.Name = "addonToolStripMenuItem";
            this.addonToolStripMenuItem.Size = new System.Drawing.Size(148, 18);
            this.addonToolStripMenuItem.Text = "Add - ons";
            this.addonToolStripMenuItem.Click += new System.EventHandler(this.addonToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.AutoSize = false;
            this.logoutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator1});
            this.logoutToolStripMenuItem.Image = global::InventoryManagementApp.Properties.Resources.logout_circle_line;
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(148, 30);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(57, 6);
            // 
            // panelProductsDisplay
            // 
            this.panelProductsDisplay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelProductsDisplay.AutoScroll = true;
            this.panelProductsDisplay.Location = new System.Drawing.Point(158, 0);
            this.panelProductsDisplay.Name = "panelProductsDisplay";
            this.panelProductsDisplay.Size = new System.Drawing.Size(440, 458);
            this.panelProductsDisplay.TabIndex = 15;
            this.panelProductsDisplay.Paint += new System.Windows.Forms.PaintEventHandler(this.panelProductsDisplay_Paint);
            // 
            // lstReceipt
            // 
            this.lstReceipt.HideSelection = false;
            this.lstReceipt.Location = new System.Drawing.Point(604, 30);
            this.lstReceipt.Name = "lstReceipt";
            this.lstReceipt.Size = new System.Drawing.Size(368, 331);
            this.lstReceipt.TabIndex = 16;
            this.lstReceipt.UseCompatibleStateImageBehavior = false;
            this.lstReceipt.SelectedIndexChanged += new System.EventHandler(this.lstReceipt_SelectedIndexChanged);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Location = new System.Drawing.Point(737, 402);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnPrint.Size = new System.Drawing.Size(235, 56);
            this.btnPrint.TabIndex = 17;
            this.btnPrint.Text = "Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemove.Location = new System.Drawing.Point(604, 402);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnRemove.Size = new System.Drawing.Size(127, 56);
            this.btnRemove.TabIndex = 18;
            this.btnRemove.Text = "Remove";
            this.btnRemove.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(734, 364);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(60, 18);
            this.lblTotal.TabIndex = 19;
            this.lblTotal.Text = "label1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(604, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 18);
            this.label1.TabIndex = 20;
            this.label1.Text = "RECEIPT";
            // 
            // FormPOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 461);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.lstReceipt);
            this.Controls.Add(this.panelProductsDisplay);
            this.Controls.Add(this.menu);
            this.Name = "FormPOS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormPOS";
            this.Load += new System.EventHandler(this.FormPOS_Load);
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem coffeeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nonCoffeeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pastriesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sandwichToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addonToolStripMenuItem;
        private System.Windows.Forms.FlowLayoutPanel panelProductsDisplay;
        private System.Windows.Forms.ListView lstReceipt;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.ToolStripMenuItem allToolStripMenuItem;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label1;
    }
}