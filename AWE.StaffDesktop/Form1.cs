using System;
using System.Data;
using System.Windows.Forms;
using System.ComponentModel;
using AWE.BLL;

namespace AWE.StaffDesktop
{
    public partial class Form1 : Form
    {
        // Current user display name (set by login form before showing)
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CurrentUserName { get; set; } = "Staff";

        // BLL layer objects (WinForms must call BLL only)
        private readonly ProductBLL _productBll = new ProductBLL();
        private readonly ReceiptBLL _receiptBll = new ReceiptBLL();
        private readonly DeliveryBLL _deliveryBll = new DeliveryBLL();
        private readonly ReportsBLL _reportsBll = new ReportsBLL();

        // Track selected product for Update/Delete operations
        private int _selectedProductId = -1;

        public Form1()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                toolStripStatusLabelUser.Text = $"Welcome, {CurrentUserName}";
            }
            catch
            {
                // ignore if status label not present
            }

            // Load data for tabs
            LoadProducts();
            LoadReceipts();
            LoadDeliveries();
        }

        // Inventory
        private void LoadProducts()
        {
            try
            {
                DataTable dt = _productBll.GetAllProducts();
                if (dgvProducts != null) dgvProducts.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CREATE - Always create new product with data from textboxes
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string name = txtProductName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Product name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return;
            }
            if (!decimal.TryParse(txtProductPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductPrice.Focus();
                return;
            }
            if (!int.TryParse(txtProductQty.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductQty.Focus();
                return;
            }

            // Always INSERT new product
            bool ok = _productBll.InsertProduct(name, price, qty);

            if (ok)
            {
                LoadProducts();
                ClearInputFields();
                MessageBox.Show("Product created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to create product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // UPDATE - Update selected product
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedProductId <= 0)
            {
                MessageBox.Show("Please select a product to update.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = txtProductName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Product name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return;
            }
            if (!decimal.TryParse(txtProductPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductPrice.Focus();
                return;
            }
            if (!int.TryParse(txtProductQty.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductQty.Focus();
                return;
            }

            bool ok = _productBll.UpdateProduct(_selectedProductId, name, price, qty);

            if (ok)
            {
                LoadProducts();
                ClearInputFields();
                MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to update product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // DELETE - Delete selected product
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProductId <= 0)
            {
                MessageBox.Show("Please select a product to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_productBll.DeleteProduct(_selectedProductId))
                {
                    LoadProducts();
                    ClearInputFields();
                    MessageBox.Show("Product deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to delete product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // CLEAR - Clear input fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void ClearInputFields()
        {
            _selectedProductId = -1;
            txtProductName.Text = string.Empty;
            txtProductPrice.Text = string.Empty;
            txtProductQty.Text = string.Empty;
            if (dgvProducts != null)
            {
                dgvProducts.ClearSelection();
            }
        }

        // Receipts
        private void LoadReceipts()
        {
            try
            {
                var dt = _receiptBll.GetAllReceipts();
                if (dgvReceipts != null) dgvReceipts.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading receipts: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNewReceipt_Click(object sender, EventArgs e)
        {
            using (var dlg = new FormCreateReceipt(_productBll, _receiptBll))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadReceipts();
                    LoadProducts();
                }
            }
        }

        private void btnCompleteReceipt_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Complete receipt function - implement based on specific business requirements.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Deliveries
        private void LoadDeliveries()
        {
            try
            {
                var dt = _deliveryBll.GetAllDeliveries();
                if (dgvDeliveries != null) dgvDeliveries.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading deliveries: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCreateDelivery_Click(object sender, EventArgs e)
        {
            using (var dlg = new FormCreateDelivery(_productBll, _deliveryBll))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDeliveries();
                    LoadProducts();
                    MessageBox.Show("Delivery note created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnConfirmDelivery_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Confirm delivery function - implement based on specific business requirements.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Reports
        private void cboReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboReportType == null) return;
            var sel = cboReportType.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(sel)) return;

            if (sel == "By Date Range")
            {
                DateTime from = DateTimePickerPrompt("Select Start Date");
                DateTime to = DateTimePickerPrompt("Select End Date");
                var dt = _reportsBll.GetSalesByDateRange(from.Date, to.Date);
                if (dgvReports != null) dgvReports.DataSource = dt;
            }
            else if (sel == "By Month")
            {
                MessageBox.Show("Monthly report - select month and call corresponding BLL method.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (sel == "Inventory Stock")
            {
                try
                {
                    var dt = _productBll.GetAllProducts();
                    if (dgvReports != null) dgvReports.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating inventory report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Utility prompts
        private static DateTime DateTimePickerPrompt(string title)
        {
            using (var form = new Form())
            using (var dtp = new DateTimePicker())
            using (var btnOk = new Button())
            {
                form.Text = title;
                form.Size = new System.Drawing.Size(300, 120);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;
                
                dtp.Format = DateTimePickerFormat.Short;
                dtp.Location = new System.Drawing.Point(20, 20);
                dtp.Width = 240;
                
                btnOk.Text = "OK";
                btnOk.Location = new System.Drawing.Point(100, 50);
                btnOk.DialogResult = DialogResult.OK;
                
                form.Controls.Add(dtp);
                form.Controls.Add(btnOk);
                form.AcceptButton = btnOk;
                
                if (form.ShowDialog() == DialogResult.OK) return dtp.Value;
                return DateTime.Now;
            }
        }

        // Handler - Click on row to load data into textboxes
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignore header clicks
            if (dgvProducts?.CurrentRow == null) return;
            
            var row = dgvProducts.CurrentRow;
            
            // Update selected ID for Update/Delete operations
            if (row.Cells["Id"].Value != null && int.TryParse(row.Cells["Id"].Value.ToString(), out int id))
            {
                _selectedProductId = id;
            }
            
            // Load data into textboxes
            if (txtProductName != null) txtProductName.Text = row.Cells["Name"].Value?.ToString() ?? string.Empty;
            if (txtProductPrice != null) txtProductPrice.Text = row.Cells["Price"].Value?.ToString() ?? string.Empty;
            if (txtProductQty != null) txtProductQty.Text = row.Cells["Quantity"].Value?.ToString() ?? string.Empty;
        }

        private void dgvProducts_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show($"Data error in column {e.ColumnIndex}: {e.Exception.Message}", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void dgvProducts_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            // Skip validation for now - handle in button clicks
        }

        // Add DataError handlers for other grids to prevent crashes
        private void dgvReceipts_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void dgvDeliveries_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void dgvReports_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }
    }
}
