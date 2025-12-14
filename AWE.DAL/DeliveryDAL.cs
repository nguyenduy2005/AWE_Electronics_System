using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AWE.DAL
{
    public class DeliveryItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class DeliveryDAL
    {
        public DataTable GetAllDeliveries()
        {
            const string sql = "SELECT Id, DeliveryNumber, CustomerName, DeliveryAddress FROM Deliveries ORDER BY Id DESC";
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

        public bool CreateDelivery(string deliveryNumber, string customerName, string address)
        {
            const string sql = "INSERT INTO Deliveries (DeliveryNumber, CustomerName, DeliveryAddress) VALUES (@num, @name, @addr)";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@num", deliveryNumber);
                cmd.Parameters.AddWithValue("@name", customerName);
                cmd.Parameters.AddWithValue("@addr", address);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Create delivery with items and decrement product quantities (ensure no negative stock)
        public bool CreateDeliveryWithItems(string deliveryNumber, string customerName, string address, List<DeliveryItem> items)
        {
            if (items == null || items.Count == 0) return false;

            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert delivery
                        var insertDelivery = new SqlCommand("INSERT INTO Deliveries (DeliveryNumber, CustomerName, DeliveryAddress) VALUES (@num, @name, @addr); SELECT SCOPE_IDENTITY();", conn, tran);
                        insertDelivery.Parameters.AddWithValue("@num", deliveryNumber);
                        insertDelivery.Parameters.AddWithValue("@name", customerName);
                        insertDelivery.Parameters.AddWithValue("@addr", address);

                        var deliveryIdObj = insertDelivery.ExecuteScalar();
                        int deliveryId = Convert.ToInt32(deliveryIdObj);

                        foreach (var item in items)
                        {
                            // Check current stock
                            var checkCmd = new SqlCommand("SELECT ISNULL(Quantity,0) FROM Products WHERE Id = @pid", conn, tran);
                            checkCmd.Parameters.AddWithValue("@pid", item.ProductId);
                            var currentObj = checkCmd.ExecuteScalar();
                            int currentQty = currentObj == null ? 0 : Convert.ToInt32(currentObj);

                            if (currentQty < item.Quantity)
                            {
                                // insufficient stock
                                throw new InvalidOperationException($"Insufficient stock for product {item.ProductId}");
                            }

                            // insert delivery item
                            var insertItem = new SqlCommand("INSERT INTO DeliveryItems (DeliveryId, ProductId, Quantity) VALUES (@did, @pid, @qty)", conn, tran);
                            insertItem.Parameters.AddWithValue("@did", deliveryId);
                            insertItem.Parameters.AddWithValue("@pid", item.ProductId);
                            insertItem.Parameters.AddWithValue("@qty", item.Quantity);
                            insertItem.ExecuteNonQuery();

                            // decrement product quantity
                            var updateProduct = new SqlCommand("UPDATE Products SET Quantity = Quantity - @qty WHERE Id = @pid", conn, tran);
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
    }
}
