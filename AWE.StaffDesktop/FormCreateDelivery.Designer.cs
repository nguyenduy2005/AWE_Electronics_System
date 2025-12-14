namespace AWE.StaffDesktop
{
    partial class FormCreateDelivery
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvAvailableProducts;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.TextBox txtItemQty;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtDeliveryNumber;
        private System.Windows.Forms.TextBox txtCustomer;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblAvailableProducts;
        private System.Windows.Forms.Label lblSelectedItems;
        private System.Windows.Forms.Label lblDeliveryInfo;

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
            dgvAvailableProducts = new DataGridView();
            dgvItems = new DataGridView();
            txtItemQty = new TextBox();
            btnAddItem = new Button();
            btnRemoveItem = new Button();
            btnSave = new Button();
            txtDeliveryNumber = new TextBox();
            txtCustomer = new TextBox();
            txtAddress = new TextBox();
            lblAvailableProducts = new Label();
            lblSelectedItems = new Label();
            lblDeliveryInfo = new Label();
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
            lblAvailableProducts.TabIndex = 9;
            lblAvailableProducts.Text = "Available Products";
            // 
            // dgvAvailableProducts
            // 
            dgvAvailableProducts.AllowUserToAddRows = false;
            dgvAvailableProducts.AllowUserToDeleteRows = false;
            dgvAvailableProducts.ColumnHeadersHeight = 29;
            dgvAvailableProducts.Location = new Point(12, 35);
            dgvAvailableProducts.Name = "dgvAvailableProducts";
            dgvAvailableProducts.ReadOnly = true;
            dgvAvailableProducts.RowHeadersWidth = 51;
            dgvAvailableProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAvailableProducts.Size = new Size(400, 280);
            dgvAvailableProducts.TabIndex = 0;
            // 
            // lblSelectedItems
            // 
            lblSelectedItems.AutoSize = true;
            lblSelectedItems.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelectedItems.Location = new Point(420, 9);
            lblSelectedItems.Name = "lblSelectedItems";
            lblSelectedItems.Size = new Size(180, 23);
            lblSelectedItems.TabIndex = 10;
            lblSelectedItems.Text = "Selected Items";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.ColumnHeadersHeight = 29;
            dgvItems.Location = new Point(420, 35);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersWidth = 51;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(400, 280);
            dgvItems.TabIndex = 1;
            // 
            // txtItemQty
            // 
            txtItemQty.Location = new Point(12, 320);
            txtItemQty.Name = "txtItemQty";
            txtItemQty.PlaceholderText = "Quantity";
            txtItemQty.Size = new Size(100, 27);
            txtItemQty.TabIndex = 2;
            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(120, 320);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(120, 27);
            btnAddItem.TabIndex = 3;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.Location = new Point(250, 320);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(120, 27);
            btnRemoveItem.TabIndex = 4;
            btnRemoveItem.Text = "Remove Item";
            btnRemoveItem.UseVisualStyleBackColor = true;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // lblDeliveryInfo
            // 
            lblDeliveryInfo.AutoSize = true;
            lblDeliveryInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDeliveryInfo.Location = new Point(12, 355);
            lblDeliveryInfo.Name = "lblDeliveryInfo";
            lblDeliveryInfo.Size = new Size(180, 23);
            lblDeliveryInfo.TabIndex = 11;
            lblDeliveryInfo.Text = "Delivery Information";
            // 
            // txtDeliveryNumber
            // 
            txtDeliveryNumber.Location = new Point(12, 385);
            txtDeliveryNumber.Name = "txtDeliveryNumber";
            txtDeliveryNumber.PlaceholderText = "Order Number *";
            txtDeliveryNumber.Size = new Size(200, 27);
            txtDeliveryNumber.TabIndex = 5;
            // 
            // txtCustomer
            // 
            txtCustomer.Location = new Point(220, 385);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.PlaceholderText = "Customer Name *";
            txtCustomer.Size = new Size(250, 27);
            txtCustomer.TabIndex = 6;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(12, 420);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Delivery Address *";
            txtAddress.Size = new Size(600, 27);
            txtAddress.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new Point(620, 385);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(200, 62);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save Delivery Note";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // FormCreateDelivery
            // 
            ClientSize = new Size(834, 461);
            Controls.Add(lblDeliveryInfo);
            Controls.Add(lblSelectedItems);
            Controls.Add(lblAvailableProducts);
            Controls.Add(dgvAvailableProducts);
            Controls.Add(dgvItems);
            Controls.Add(txtItemQty);
            Controls.Add(btnAddItem);
            Controls.Add(btnRemoveItem);
            Controls.Add(txtDeliveryNumber);
            Controls.Add(txtCustomer);
            Controls.Add(txtAddress);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCreateDelivery";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Create Delivery Note";
            Load += FormCreateDelivery_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAvailableProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
