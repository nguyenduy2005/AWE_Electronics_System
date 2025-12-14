using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using AWE.BLL;

namespace AWE.StaffDesktop
{
    /// <summary>
    /// Form for creating delivery notes with product items.
    /// Validates inventory availability and decrements stock upon successful delivery creation.
    /// </summary>
    public partial class FormCreateDelivery : Form
    {
        private readonly ProductBLL _productBll;
        private readonly DeliveryBLL _deliveryBll;

        public FormCreateDelivery(ProductBLL productBll, DeliveryBLL deliveryBll)
        {
            _productBll = productBll ?? throw new ArgumentNullException(nameof(productBll));
            _deliveryBll = deliveryBll ?? throw new ArgumentNullException(nameof(deliveryBll));
            InitializeComponent();
        }

        private DataTable _products;

        private void FormCreateDelivery_Load(object sender, EventArgs e)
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

        /// <summary>
        /// Loads available products from the database.
        /// </summary>
        private void LoadProducts()
        {
            _products = _productBll.GetAllProducts();
            dgvAvailableProducts.DataSource = _products;
            dgvAvailableProducts.ReadOnly = true;
            dgvAvailableProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        /// <summary>
        /// Adds selected product to the delivery items list.
        /// </summary>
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
                int availableQty = Convert.ToInt32(row.Cells["Quantity"].Value);

                if (!int.TryParse(txtItemQty.Text, out int qty) || qty <= 0)
                {
                    MessageBox.Show("Quantity must be a positive integer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtItemQty.Focus();
                    return;
                }

                if (qty > availableQty)
                {
                    MessageBox.Show($"Requested quantity ({qty}) exceeds available stock ({availableQty}).", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dt = dgvItems.DataSource as DataTable;
                if (dt == null)
                {
                    dt = new DataTable();
                    dt.Columns.Add("ProductId", typeof(int));
                    dt.Columns.Add("Name", typeof(string));
                    dt.Columns.Add("Quantity", typeof(int));
                    dgvItems.DataSource = dt;
                }

                bool productExists = false;
                foreach (DataRow existingRow in dt.Rows)
                {
                    if (Convert.ToInt32(existingRow["ProductId"]) == productId)
                    {
                        int currentQty = Convert.ToInt32(existingRow["Quantity"]);
                        int newQty = currentQty + qty;
                        if (newQty > availableQty)
                        {
                            MessageBox.Show($"Total quantity ({newQty}) exceeds available stock ({availableQty}).", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        existingRow["Quantity"] = newQty;
                        productExists = true;
                        break;
                    }
                }

                if (!productExists)
                {
                    dt.Rows.Add(productId, name, qty);
                }

                txtItemQty.Clear();
                txtItemQty.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Removes selected item from the delivery items list.
        /// </summary>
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

        /// <summary>
        /// Validates and saves the delivery note to the database.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string deliveryNumber = txtDeliveryNumber.Text.Trim();
                if (string.IsNullOrEmpty(deliveryNumber))
                {
                    MessageBox.Show("Delivery number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDeliveryNumber.Focus();
                    return;
                }

                string customer = txtCustomer.Text.Trim();
                if (string.IsNullOrEmpty(customer))
                {
                    MessageBox.Show("Customer name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCustomer.Focus();
                    return;
                }

                string address = txtAddress.Text.Trim();
                if (string.IsNullOrEmpty(address))
                {
                    MessageBox.Show("Delivery address is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAddress.Focus();
                    return;
                }

                var itemsTable = dgvItems.DataSource as DataTable;
                if (itemsTable == null || itemsTable.Rows.Count == 0)
                {
                    MessageBox.Show("Please add at least one product to the delivery note.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var items = new List<AWE.BLL.DeliveryItem>();
                foreach (DataRow r in itemsTable.Rows)
                {
                    items.Add(new AWE.BLL.DeliveryItem
                    {
                        ProductId = Convert.ToInt32(r["ProductId"]),
                        Quantity = Convert.ToInt32(r["Quantity"])
                    });
                }

                btnSave.Enabled = false;
                Cursor = Cursors.WaitCursor;

                bool ok = _deliveryBll.CreateDeliveryWithItems(deliveryNumber, customer, address, items);
                
                if (ok)
                {
                    MessageBox.Show("Delivery note created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to create delivery note. Please check stock availability.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving delivery note: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }
}
