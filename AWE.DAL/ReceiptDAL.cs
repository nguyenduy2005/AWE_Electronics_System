using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AWE.DAL
{
    public class ReceiptItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class ReceiptDAL
    {
        public DataTable GetAllReceipts()
        {
            const string sql = "SELECT Id, ReceiptNumber, ReceiptDate, Supplier FROM Receipts ORDER BY ReceiptDate DESC";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        // Create receipt with items and update product quantities (increment)
        public bool CreateReceiptWithItems(string receiptNumber, DateTime date, string supplier, List<ReceiptItem> items)
        {
            if (items == null || items.Count == 0) return false;

            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert receipt
                        var insertReceipt = new SqlCommand("INSERT INTO Receipts (ReceiptNumber, ReceiptDate, Supplier) VALUES (@num, @date, @supplier); SELECT SCOPE_IDENTITY();", conn, tran);
                        insertReceipt.Parameters.AddWithValue("@num", receiptNumber);
                        insertReceipt.Parameters.AddWithValue("@date", date);
                        insertReceipt.Parameters.AddWithValue("@supplier", supplier);

                        var receiptIdObj = insertReceipt.ExecuteScalar();
                        int receiptId = Convert.ToInt32(receiptIdObj);

                        // Insert items and update product quantity
                        foreach (var item in items)
                        {
                            var insertItem = new SqlCommand("INSERT INTO ReceiptItems (ReceiptId, ProductId, Quantity, UnitPrice) VALUES (@rid, @pid, @qty, @price)", conn, tran);
                            insertItem.Parameters.AddWithValue("@rid", receiptId);
                            insertItem.Parameters.AddWithValue("@pid", item.ProductId);
                            insertItem.Parameters.AddWithValue("@qty", item.Quantity);
                            insertItem.Parameters.AddWithValue("@price", item.UnitPrice);
                            insertItem.ExecuteNonQuery();

                            var updateProduct = new SqlCommand("UPDATE Products SET Quantity = ISNULL(Quantity,0) + @qty WHERE Id = @pid", conn, tran);
                            updateProduct.Parameters.AddWithValue("@qty", item.Quantity);
                            updateProduct.Parameters.AddWithValue("@pid", item.ProductId);
                            updateProduct.ExecuteNonQuery();
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        return false;
                    }
                }
            }
        }

        // Basic single receipt creation kept for compatibility
        public bool CreateReceipt(string receiptNumber, DateTime date, string supplier)
        {
            const string sql = "INSERT INTO Receipts (ReceiptNumber, ReceiptDate, Supplier) VALUES (@num, @date, @supplier)";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@num", receiptNumber);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@supplier", supplier);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
