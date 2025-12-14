namespace AWE.StaffDesktop
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelUser;

        // Tab1 controls (Inventory)
        private System.Windows.Forms.TabPage tabPageInventory;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.GroupBox groupBoxProductDetails;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.TextBox txtProductPrice;
        private System.Windows.Forms.TextBox txtProductQty;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblQuantity;

        // Tab2 controls (Goods Received)
        private System.Windows.Forms.TabPage tabPageGoodsReceived;
        private System.Windows.Forms.DataGridView dgvReceipts;
        private System.Windows.Forms.Button btnNewReceipt;
        private System.Windows.Forms.Button btnCompleteReceipt;

        // Tab3 controls (Delivery)
        private System.Windows.Forms.TabPage tabPageDelivery;
        private System.Windows.Forms.DataGridView dgvDeliveries;
        private System.Windows.Forms.Button btnCreateDelivery;
        private System.Windows.Forms.Button btnConfirmDelivery;

        // Tab4 controls (Reports)
        private System.Windows.Forms.TabPage tabPageReports;
        private System.Windows.Forms.ComboBox cboReportType;
        private System.Windows.Forms.DataGridView dgvReports;
        private System.Windows.Forms.Label lblReportType;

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
            tabControlMain = new TabControl();
            tabPageInventory = new TabPage();
            dgvProducts = new DataGridView();
            groupBoxProductDetails = new GroupBox();
            lblProductName = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            txtProductName = new TextBox();
            txtProductPrice = new TextBox();
            txtProductQty = new TextBox();
            btnCreate = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            tabPageGoodsReceived = new TabPage();
            dgvReceipts = new DataGridView();
            btnNewReceipt = new Button();
            btnCompleteReceipt = new Button();
            tabPageDelivery = new TabPage();
            dgvDeliveries = new DataGridView();
            btnCreateDelivery = new Button();
            btnConfirmDelivery = new Button();
            tabPageReports = new TabPage();
            lblReportType = new Label();
            cboReportType = new ComboBox();
            dgvReports = new DataGridView();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabelUser = new ToolStripStatusLabel();
            tabControlMain.SuspendLayout();
            tabPageInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            groupBoxProductDetails.SuspendLayout();
            tabPageGoodsReceived.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReceipts).BeginInit();
            tabPageDelivery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeliveries).BeginInit();
            tabPageReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPageInventory);
            tabControlMain.Controls.Add(tabPageGoodsReceived);
            tabControlMain.Controls.Add(tabPageDelivery);
            tabControlMain.Controls.Add(tabPageReports);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(0, 0);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.Padding = new Point(20, 6);
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(900, 530);
            tabControlMain.TabIndex = 0;
            // 
            // tabPageInventory
            // 
            tabPageInventory.Controls.Add(dgvProducts);
            tabPageInventory.Controls.Add(groupBoxProductDetails);
            tabPageInventory.Location = new Point(4, 32);
            tabPageInventory.Name = "tabPageInventory";
            tabPageInventory.Padding = new Padding(15);
            tabPageInventory.Size = new Size(892, 494);
            tabPageInventory.TabIndex = 0;
            tabPageInventory.Text = "Product Management";
            tabPageInventory.BackColor = Color.White;
            // 
            // dgvProducts
            // 
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.Fixed3D;
            dgvProducts.ColumnHeadersHeight = 35;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProducts.Location = new Point(15, 15);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 30;
            dgvProducts.RowTemplate.Height = 30;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(862, 280);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;
            dgvProducts.DataError += dgvProducts_DataError;
            // 
            // groupBoxProductDetails
            // 
            groupBoxProductDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxProductDetails.Controls.Add(lblProductName);
            groupBoxProductDetails.Controls.Add(txtProductName);
            groupBoxProductDetails.Controls.Add(lblPrice);
            groupBoxProductDetails.Controls.Add(txtProductPrice);
            groupBoxProductDetails.Controls.Add(lblQuantity);
            groupBoxProductDetails.Controls.Add(txtProductQty);
            groupBoxProductDetails.Controls.Add(btnCreate);
            groupBoxProductDetails.Controls.Add(btnUpdate);
            groupBoxProductDetails.Controls.Add(btnDelete);
            groupBoxProductDetails.Controls.Add(btnClear);
            groupBoxProductDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBoxProductDetails.Location = new Point(15, 305);
            groupBoxProductDetails.Name = "groupBoxProductDetails";
            groupBoxProductDetails.Size = new Size(862, 170);
            groupBoxProductDetails.TabIndex = 1;
            groupBoxProductDetails.TabStop = false;
            groupBoxProductDetails.Text = "Product Details (Click row to load, then Create/Update/Delete)";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Segoe UI", 9F);
            lblProductName.Location = new Point(20, 35);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(90, 20);
            lblProductName.Text = "Product Name:";
            // 
            // txtProductName
            // 
            txtProductName.Font = new Font("Segoe UI", 10F);
            txtProductName.Location = new Point(20, 58);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(350, 30);
            txtProductName.TabIndex = 0;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 9F);
            lblPrice.Location = new Point(400, 35);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(45, 20);
            lblPrice.Text = "Price:";
            // 
            // txtProductPrice
            // 
            txtProductPrice.Font = new Font("Segoe UI", 10F);
            txtProductPrice.Location = new Point(400, 58);
            txtProductPrice.Name = "txtProductPrice";
            txtProductPrice.Size = new Size(150, 30);
            txtProductPrice.TabIndex = 1;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI", 9F);
            lblQuantity.Location = new Point(580, 35);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(65, 20);
            lblQuantity.Text = "Quantity:";
            // 
            // txtProductQty
            // 
            txtProductQty.Font = new Font("Segoe UI", 10F);
            txtProductQty.Location = new Point(580, 58);
            txtProductQty.Name = "txtProductQty";
            txtProductQty.Size = new Size(120, 30);
            txtProductQty.TabIndex = 2;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(40, 167, 69);
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(20, 110);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(110, 40);
            btnCreate.TabIndex = 3;
            btnCreate.Text = "➕ CREATE";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(0, 123, 255);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(140, 110);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 40);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "✏️ UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(260, 110);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 40);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "🗑️ DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(108, 117, 125);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(380, 110);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 40);
            btnClear.TabIndex = 6;
            btnClear.Text = "🔄 CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // tabPageGoodsReceived
            // 
            tabPageGoodsReceived.Controls.Add(dgvReceipts);
            tabPageGoodsReceived.Controls.Add(btnNewReceipt);
            tabPageGoodsReceived.Controls.Add(btnCompleteReceipt);
            tabPageGoodsReceived.Location = new Point(4, 32);
            tabPageGoodsReceived.Name = "tabPageGoodsReceived";
            tabPageGoodsReceived.Padding = new Padding(15);
            tabPageGoodsReceived.Size = new Size(892, 494);
            tabPageGoodsReceived.TabIndex = 1;
            tabPageGoodsReceived.Text = "Goods Received";
            tabPageGoodsReceived.BackColor = Color.White;
            // 
            // dgvReceipts
            // 
            dgvReceipts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvReceipts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReceipts.BackgroundColor = Color.White;
            dgvReceipts.ColumnHeadersHeight = 35;
            dgvReceipts.Location = new Point(15, 15);
            dgvReceipts.Name = "dgvReceipts";
            dgvReceipts.RowHeadersWidth = 30;
            dgvReceipts.RowTemplate.Height = 30;
            dgvReceipts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReceipts.Size = new Size(862, 380);
            dgvReceipts.TabIndex = 0;
            dgvReceipts.DataError += dgvReceipts_DataError;
            // 
            // btnNewReceipt
            // 
            btnNewReceipt.BackColor = Color.FromArgb(40, 167, 69);
            btnNewReceipt.FlatStyle = FlatStyle.Flat;
            btnNewReceipt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNewReceipt.ForeColor = Color.White;
            btnNewReceipt.Location = new Point(15, 410);
            btnNewReceipt.Name = "btnNewReceipt";
            btnNewReceipt.Size = new Size(150, 45);
            btnNewReceipt.TabIndex = 1;
            btnNewReceipt.Text = "➕ New Receipt";
            btnNewReceipt.UseVisualStyleBackColor = false;
            btnNewReceipt.Click += btnNewReceipt_Click;
            // 
            // btnCompleteReceipt
            // 
            btnCompleteReceipt.BackColor = Color.FromArgb(0, 123, 255);
            btnCompleteReceipt.FlatStyle = FlatStyle.Flat;
            btnCompleteReceipt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCompleteReceipt.ForeColor = Color.White;
            btnCompleteReceipt.Location = new Point(180, 410);
            btnCompleteReceipt.Name = "btnCompleteReceipt";
            btnCompleteReceipt.Size = new Size(150, 45);
            btnCompleteReceipt.TabIndex = 2;
            btnCompleteReceipt.Text = "✅ Complete";
            btnCompleteReceipt.UseVisualStyleBackColor = false;
            btnCompleteReceipt.Click += btnCompleteReceipt_Click;
            // 
            // tabPageDelivery
            // 
            tabPageDelivery.Controls.Add(dgvDeliveries);
            tabPageDelivery.Controls.Add(btnCreateDelivery);
            tabPageDelivery.Controls.Add(btnConfirmDelivery);
            tabPageDelivery.Location = new Point(4, 32);
            tabPageDelivery.Name = "tabPageDelivery";
            tabPageDelivery.Padding = new Padding(15);
            tabPageDelivery.Size = new Size(892, 494);
            tabPageDelivery.TabIndex = 2;
            tabPageDelivery.Text = "Delivery Notes";
            tabPageDelivery.BackColor = Color.White;
            // 
            // dgvDeliveries
            // 
            dgvDeliveries.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvDeliveries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDeliveries.BackgroundColor = Color.White;
            dgvDeliveries.ColumnHeadersHeight = 35;
            dgvDeliveries.Location = new Point(15, 15);
            dgvDeliveries.Name = "dgvDeliveries";
            dgvDeliveries.RowHeadersWidth = 30;
            dgvDeliveries.RowTemplate.Height = 30;
            dgvDeliveries.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeliveries.Size = new Size(862, 380);
            dgvDeliveries.TabIndex = 0;
            dgvDeliveries.DataError += dgvDeliveries_DataError;
            // 
            // btnCreateDelivery
            // 
            btnCreateDelivery.BackColor = Color.FromArgb(40, 167, 69);
            btnCreateDelivery.FlatStyle = FlatStyle.Flat;
            btnCreateDelivery.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCreateDelivery.ForeColor = Color.White;
            btnCreateDelivery.Location = new Point(15, 410);
            btnCreateDelivery.Name = "btnCreateDelivery";
            btnCreateDelivery.Size = new Size(150, 45);
            btnCreateDelivery.TabIndex = 1;
            btnCreateDelivery.Text = "➕ New Delivery";
            btnCreateDelivery.UseVisualStyleBackColor = false;
            btnCreateDelivery.Click += btnCreateDelivery_Click;
            // 
            // btnConfirmDelivery
            // 
            btnConfirmDelivery.BackColor = Color.FromArgb(0, 123, 255);
            btnConfirmDelivery.FlatStyle = FlatStyle.Flat;
            btnConfirmDelivery.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirmDelivery.ForeColor = Color.White;
            btnConfirmDelivery.Location = new Point(180, 410);
            btnConfirmDelivery.Name = "btnConfirmDelivery";
            btnConfirmDelivery.Size = new Size(180, 45);
            btnConfirmDelivery.TabIndex = 2;
            btnConfirmDelivery.Text = "✅ Confirm Delivery";
            btnConfirmDelivery.UseVisualStyleBackColor = false;
            btnConfirmDelivery.Click += btnConfirmDelivery_Click;
            // 
            // tabPageReports
            // 
            tabPageReports.Controls.Add(lblReportType);
            tabPageReports.Controls.Add(cboReportType);
            tabPageReports.Controls.Add(dgvReports);
            tabPageReports.Location = new Point(4, 32);
            tabPageReports.Name = "tabPageReports";
            tabPageReports.Padding = new Padding(15);
            tabPageReports.Size = new Size(892, 494);
            tabPageReports.TabIndex = 3;
            tabPageReports.Text = "Reports & Statistics";
            tabPageReports.BackColor = Color.White;
            // 
            // lblReportType
            // 
            lblReportType.AutoSize = true;
            lblReportType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblReportType.Location = new Point(15, 18);
            lblReportType.Name = "lblReportType";
            lblReportType.Size = new Size(100, 23);
            lblReportType.Text = "Report Type:";
            // 
            // cboReportType
            // 
            cboReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReportType.Font = new Font("Segoe UI", 10F);
            cboReportType.Items.AddRange(new object[] { "By Date Range", "By Month", "Inventory Stock" });
            cboReportType.Location = new Point(130, 15);
            cboReportType.Name = "cboReportType";
            cboReportType.Size = new Size(200, 31);
            cboReportType.TabIndex = 0;
            cboReportType.SelectedIndexChanged += cboReportType_SelectedIndexChanged;
            // 
            // dgvReports
            // 
            dgvReports.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReports.BackgroundColor = Color.White;
            dgvReports.ColumnHeadersHeight = 35;
            dgvReports.Location = new Point(15, 55);
            dgvReports.Name = "dgvReports";
            dgvReports.RowHeadersWidth = 30;
            dgvReports.RowTemplate.Height = 30;
            dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReports.Size = new Size(862, 420);
            dgvReports.TabIndex = 1;
            dgvReports.DataError += dgvReports_DataError;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = Color.FromArgb(52, 58, 64);
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelUser });
            statusStrip1.Location = new Point(0, 530);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(900, 30);
            statusStrip1.TabIndex = 1;
            // 
            // toolStripStatusLabelUser
            // 
            toolStripStatusLabelUser.Font = new Font("Segoe UI", 10F);
            toolStripStatusLabelUser.ForeColor = Color.White;
            toolStripStatusLabelUser.Name = "toolStripStatusLabelUser";
            toolStripStatusLabelUser.Size = new Size(160, 24);
            toolStripStatusLabelUser.Text = "Welcome, Staff";
            // 
            // Form1
            // 
            ClientSize = new Size(900, 560);
            Controls.Add(tabControlMain);
            Controls.Add(statusStrip1);
            MinimumSize = new Size(920, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AWE Electronics - Staff Management";
            tabControlMain.ResumeLayout(false);
            tabPageInventory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            groupBoxProductDetails.ResumeLayout(false);
            groupBoxProductDetails.PerformLayout();
            tabPageGoodsReceived.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReceipts).EndInit();
            tabPageDelivery.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDeliveries).EndInit();
            tabPageReports.ResumeLayout(false);
            tabPageReports.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
