using System;
using System.Collections.Generic;
using System.Data;
using AWE.DAL;

namespace AWE.BLL
{
    public class ReceiptItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class ReceiptBLL
    {
        private readonly ReceiptDAL _dal = new ReceiptDAL();

        public DataTable GetAllReceipts() => _dal.GetAllReceipts();

        public bool CreateReceipt(string receiptNumber, DateTime date, string supplier) => _dal.CreateReceipt(receiptNumber, date, supplier);

        public bool CreateReceiptWithItems(string receiptNumber, DateTime date, string supplier, List<ReceiptItem> items)
        {
            if (items == null || items.Count == 0) return false;
            // Business rules could be added here
            return _dal.CreateReceiptWithItems(receiptNumber, date, supplier, items: items.ConvertAll(i => new DAL.ReceiptItem { ProductId = i.ProductId, Quantity = i.Quantity, UnitPrice = i.UnitPrice }));
        }
    }
}
