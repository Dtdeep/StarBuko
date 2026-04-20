namespace StarBuko
{
    public class TransactionItem
    {
        public int ItemId { get; set; }
        public int TransactionId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string CupSize { get; set; } // "Regular", "Grande", "Venti"

        public TransactionItem() { }

        public TransactionItem(int productId, int quantity, decimal unitPrice, string cupSize)
        {
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
            CupSize = cupSize;
            TotalPrice = quantity * unitPrice;
        }
    }
}