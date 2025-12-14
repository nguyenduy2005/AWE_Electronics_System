namespace AWE.StaffDesktop
{
    partial class FormCreateReceipt
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvAvailableProducts;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.TextBox txtItemQty;
        private System.Windows.Forms.TextBox txtItemPrice;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtReceiptNumber;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.Label lblAvailableProducts;
        private System.Windows.Forms.Label lblSelectedItems;
        private System.Windows.Forms.Label lblReceiptInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dgvAvailableProducts = new DataGridView();
            dgvItems = new DataGridView();
            txtItemQty = new TextBox();
            txtItemPrice = new TextBox();
            btnAddItem = new Button();
            btnRemoveItem = new Button();
            btnSave = new Button();
            txtReceiptNumber = new TextBox();
            txtSupplier = new TextBox();
            lblAvailableProducts = new Label();
            lblSelectedItems = new Label();
            lblReceiptInfo = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvAvailableProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();

            // 
            // lblAvailableProducts
            // 
            lblAvailableProducts.AutoSize = true;
            lblAvailableProducts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAvailableProducts.Location = new Point(12, 9);
            lblAvailableProducts.Name = "lblAvailableProducts";
            lblAvailableProducts.Size = new Size(140, 23);
            lblAvailableProducts.Text = "Available Products";

            // 
            // dgvAvailableProducts
            // 
            dgvAvailableProducts.AllowUserToAddRows = false;
            dgvAvailableProducts.AllowUserToDeleteRows = false;
            dgvAvailableProducts.Location = new Point(12, 35);
            dgvAvailableProducts.Size = new Size(400, 280);
            dgvAvailableProducts.ReadOnly = true;
            dgvAvailableProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // 
            // lblSelectedItems
            // 
            lblSelectedItems.AutoSize = true;
            lblSelectedItems.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelectedItems.Location = new Point(420, 9);
            lblSelectedItems.Name = "lblSelectedItems";
            lblSelectedItems.Size = new Size(180, 23);
            lblSelectedItems.Text = "Receipt Items";

            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.Location = new Point(420, 35);
            dgvItems.Size = new Size(400, 280);
            dgvItems.ReadOnly = true;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // 
            // txtItemQty
            // 
            txtItemQty.Location = new Point(12, 320);
            txtItemQty.Size = new Size(80, 27);
            txtItemQty.PlaceholderText = "Quantity";

            // 
            // txtItemPrice
            // 
            txtItemPrice.Location = new Point(100, 320);
            txtItemPrice.Size = new Size(100, 27);
            txtItemPrice.PlaceholderText = "Unit Price";

            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(210, 320);
            btnAddItem.Size = new Size(100, 27);
            btnAddItem.Text = "Add Item";
            btnAddItem.Click += btnAddItem_Click;

            // 
            // btnRemoveItem
            // 
            btnRemoveItem.Location = new Point(320, 320);
            btnRemoveItem.Size = new Size(100, 27);
            btnRemoveItem.Text = "Remove";
            btnRemoveItem.Click += btnRemoveItem_Click;

            // 
            // lblReceiptInfo
            // 
            lblReceiptInfo.AutoSize = true;
            lblReceiptInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblReceiptInfo.Location = new Point(12, 355);
            lblReceiptInfo.Name = "lblReceiptInfo";
            lblReceiptInfo.Size = new Size(180, 23);
            lblReceiptInfo.Text = "Receipt Information";

            // 
            // txtReceiptNumber
            // 
            txtReceiptNumber.Location = new Point(12, 385);
            txtReceiptNumber.Size = new Size(200, 27);
            txtReceiptNumber.PlaceholderText = "Receipt Number *";

            // 
            // txtSupplier
            // 
            txtSupplier.Location = new Point(220, 385);
            txtSupplier.Size = new Size(250, 27);
            txtSupplier.PlaceholderText = "Supplier Name *";

            // 
            // btnSave
            // 
            btnSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new Point(620, 370);
            btnSave.Size = new Size(200, 50);
            btnSave.Text = "Save Receipt";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // 
            // FormCreateReceipt
            // 
            ClientSize = new Size(840, 440);
            Controls.Add(lblAvailableProducts);
            Controls.Add(dgvAvailableProducts);
            Controls.Add(lblSelectedItems);
            Controls.Add(dgvItems);
            Controls.Add(txtItemQty);
            Controls.Add(txtItemPrice);
            Controls.Add(btnAddItem);
            Controls.Add(btnRemoveItem);
            Controls.Add(lblReceiptInfo);
            Controls.Add(txtReceiptNumber);
            Controls.Add(txtSupplier);
            Controls.Add(btnSave);

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCreateReceipt";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Create Goods Receipt";
            Load += FormCreateReceipt_Load;

            ((System.ComponentModel.ISupportInitialize)dgvAvailableProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
