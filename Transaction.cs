using System;
using System.Collections.Generic;

namespace StarBuko
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int CashierId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountTendered { get; set; }
        public decimal ChangeAmount { get; set; }
        public List<TransactionItem> Items { get; set; }

        public Transaction()
        {
            Items = new List<TransactionItem>();
            TransactionDate = DateTime.Now;
        }
    }
}