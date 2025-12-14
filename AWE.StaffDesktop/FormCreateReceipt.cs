using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AWE.BLL;

namespace AWE.StaffDesktop
{
    public partial class FormCreateReceipt : Form
    {
        private readonly ProductBLL _productBll;
        private readonly ReceiptBLL _receiptBll;

        public FormCreateReceipt(ProductBLL productBll, ReceiptBLL receiptBll)
        {
            _productBll = productBll ?? throw new ArgumentNullException(nameof(productBll));
            _receiptBll = receiptBll ?? throw new ArgumentNullException(nameof(receiptBll));
            InitializeComponent();
        }

        private DataTable _products;

        private void FormCreateReceipt_Load(object sender, EventArgs e)
        {
            try
            {
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            _products = _productBll.GetAllProducts();
            dgvAvailableProducts.DataSource = _products;
            dgvAvailableProducts.ReadOnly = true;
            dgvAvailableProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAvailableProducts.CurrentRow == null)
                {
                    MessageBox.Show("Please select a product from the list.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var row = dgvAvailableProducts.CurrentRow;
                int productId = Convert.ToInt32(row.Cells["Id"].Value);
                string name = row.Cells["Name"].Value?.ToString();

                if (!int.TryParse(txtItemQty.Text, out int qty) || qty <= 0)
                {
                    MessageBox.Show("Quantity must be a positive integer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtItemQty.Focus();
                    return;
                }

                if (!decimal.TryParse(txtItemPrice.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Unit price must be a non-negative number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtItemPrice.Focus();
                    return;
                }

                // Add to items grid
                var dt = dgvItems.DataSource as DataTable;
                if (dt == null)
                {
                    dt = new DataTable();
                    dt.Columns.Add("ProductId", typeof(int));
                    dt.Columns.Add("Name", typeof(string));
                    dt.Columns.Add("Quantity", typeof(int));
                    dt.Columns.Add("UnitPrice", typeof(decimal));
                    dgvItems.DataSource = dt;
                }

                // Check if product already exists in the list
                bool exists = false;
                foreach (DataRow existingRow in dt.Rows)
                {
                    if (Convert.ToInt32(existingRow["ProductId"]) == productId)
                    {
                        // Update quantity and price (update to latest price)
                        existingRow["Quantity"] = Convert.ToInt32(existingRow["Quantity"]) + qty;
                        existingRow["UnitPrice"] = price;
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    dt.Rows.Add(productId, name, qty, price);
                }

                txtItemQty.Clear();
                txtItemPrice.Clear();
                txtItemQty.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvItems.CurrentRow == null)
                {
                    MessageBox.Show("Please select an item to remove.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = MessageBox.Show("Are you sure you want to remove this item?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    var row = (dgvItems.DataSource as DataTable).Rows[dgvItems.CurrentRow.Index];
                    row.Delete();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing item: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string receiptNumber = txtReceiptNumber.Text.Trim();
                if (string.IsNullOrEmpty(receiptNumber))
                {
                    MessageBox.Show("Receipt number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtReceiptNumber.Focus();
                    return;
                }

                string supplier = txtSupplier.Text.Trim();
                if (string.IsNullOrEmpty(supplier))
                {
                    MessageBox.Show("Supplier name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSupplier.Focus();
                    return;
                }

                var itemsTable = dgvItems.DataSource as DataTable;
                if (itemsTable == null || itemsTable.Rows.Count == 0)
                {
                    MessageBox.Show("Please add at least one product to the receipt.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var items = new List<AWE.BLL.ReceiptItem>();
                foreach (DataRow r in itemsTable.Rows)
                {
                    items.Add(new AWE.BLL.ReceiptItem
                    {
                        ProductId = Convert.ToInt32(r["ProductId"]),
                        Quantity = Convert.ToInt32(r["Quantity"]),
                        UnitPrice = Convert.ToDecimal(r["UnitPrice"])
                    });
                }

                btnSave.Enabled = false;
                Cursor = Cursors.WaitCursor;

                bool ok = _receiptBll.CreateReceiptWithItems(receiptNumber, DateTime.Now, supplier, items);
                
                if (ok)
                {
                    MessageBox.Show("Receipt created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to create receipt. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving receipt: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }
}
