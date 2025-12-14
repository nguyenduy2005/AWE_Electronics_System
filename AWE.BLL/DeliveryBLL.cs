using System.Collections.Generic;
using System.Data;
using AWE.DAL;

namespace AWE.BLL
{
    /// <summary>
    /// Represents a delivery item with product and quantity information.
    /// </summary>
    public class DeliveryItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    /// <summary>
    /// Business Logic Layer for Delivery/Goods Dispatch management.
    /// Handles creation and retrieval of delivery notes with inventory management.
    /// </summary>
    public class DeliveryBLL
    {
        private readonly DeliveryDAL _dal = new DeliveryDAL();

        /// <summary>
        /// Retrieves all delivery records from the database.
        /// </summary>
        /// <returns>DataTable with delivery information</returns>
        public DataTable GetAllDeliveries() => _dal.GetAllDeliveries();

        /// <summary>
        /// Creates a delivery record without items.
        /// </summary>
        /// <param name="deliveryNumber">Unique delivery number</param>
        /// <param name="customerName">Customer name</param>
        /// <param name="address">Delivery address</param>
        /// <returns>True if creation successful</returns>
        public bool CreateDelivery(string deliveryNumber, string customerName, string address) 
            => _dal.CreateDelivery(deliveryNumber, customerName, address);

        /// <summary>
        /// Creates a delivery with associated items and updates product inventory.
        /// Validates that sufficient stock is available for all items.
        /// Uses database transaction to ensure data consistency.
        /// </summary>
        /// <param name="deliveryNumber">Unique delivery number</param>
        /// <param name="customerName">Customer name</param>
        /// <param name="address">Delivery address</param>
        /// <param name="items">List of delivery items with product IDs and quantities</param>
        /// <returns>True if delivery created successfully, false if validation fails or insufficient stock</returns>
        public bool CreateDeliveryWithItems(string deliveryNumber, string customerName, string address, List<DeliveryItem> items)
        {
            if (items == null || items.Count == 0) return false;
            
            var dalItems = new List<DAL.DeliveryItem>();
            foreach (var i in items) 
            {
                dalItems.Add(new DAL.DeliveryItem 
                { 
                    ProductId = i.ProductId, 
                    Quantity = i.Quantity 
                });
            }
            
            return _dal.CreateDeliveryWithItems(deliveryNumber, customerName, address, dalItems);
        }

        /// <summary>
        /// Validates delivery number format and uniqueness requirements.
        /// </summary>
        /// <param name="deliveryNumber">Delivery number to validate</param>
        /// <returns>True if valid format</returns>
        public bool ValidateDeliveryNumber(string deliveryNumber)
        {
            return !string.IsNullOrWhiteSpace(deliveryNumber) && deliveryNumber.Length <= 50;
        }

        /// <summary>
        /// Validates customer information.
        /// </summary>
        /// <param name="customerName">Customer name</param>
        /// <param name="address">Delivery address</param>
        /// <returns>True if both fields are non-empty</returns>
        public bool ValidateCustomerInfo(string customerName, string address)
        {
            return !string.IsNullOrWhiteSpace(customerName) && !string.IsNullOrWhiteSpace(address);
        }
    }
}
