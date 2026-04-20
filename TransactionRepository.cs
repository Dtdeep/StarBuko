using MySql.Data.MySqlClient;

namespace StarBuko
{
    public class TransactionRepository
    {
        // Save complete transaction with all items to database
        public bool SaveTransaction(Transaction transaction)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // Insert transaction
                    string query = "INSERT INTO transactions (cashier_id, total_amount, amount_tendered, change_amount) " +
                        "VALUES (@cashierId, @totalAmount, @amountTendered, @changeAmount); SELECT LAST_INSERT_ID();";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@cashierId", transaction.CashierId);
                    cmd.Parameters.AddWithValue("@totalAmount", transaction.TotalAmount);
                    cmd.Parameters.AddWithValue("@amountTendered", transaction.AmountTendered);
                    cmd.Parameters.AddWithValue("@changeAmount", transaction.ChangeAmount);

                    int transactionId = Convert.ToInt32(cmd.ExecuteScalar());
                    transaction.TransactionId = transactionId;

                    // Insert transaction items
                    foreach (var item in transaction.Items)
                    {
                        string itemQuery = "INSERT INTO transaction_items (transaction_id, product_id, quantity, unit_price, total_price, cup_size) " +
                            "VALUES (@transactionId, @productId, @quantity, @unitPrice, @totalPrice, @cupSize)";

                        MySqlCommand itemCmd = new MySqlCommand(itemQuery, conn);
                        itemCmd.Parameters.AddWithValue("@transactionId", transactionId);
                        itemCmd.Parameters.AddWithValue("@productId", item.ProductId);
                        itemCmd.Parameters.AddWithValue("@quantity", item.Quantity);
                        itemCmd.Parameters.AddWithValue("@unitPrice", item.UnitPrice);
                        itemCmd.Parameters.AddWithValue("@totalPrice", item.TotalPrice);
                        itemCmd.Parameters.AddWithValue("@cupSize", item.CupSize);

                        itemCmd.ExecuteNonQuery();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save Transaction Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public List<Transaction> GetAllTransactions()
        {
            List<Transaction> transactions = new List<Transaction>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT transaction_id, transaction_date, total_amount FROM transactions ORDER BY transaction_date DESC";
                    using MySqlCommand cmd = new MySqlCommand(query, conn);
                    using MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        transactions.Add(new Transaction
                        {
                            TransactionId = reader.GetInt32("transaction_id"),
                            TransactionDate = reader.GetDateTime("transaction_date"),
                            TotalAmount = reader.GetDecimal("total_amount")
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Load Report Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return transactions;
        }
    }
}