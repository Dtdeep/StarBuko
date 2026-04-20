using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StarBuko
{
    public class TransactionReportForm : Form
    {
        private readonly DataGridView reportGrid;
        private readonly Label grandTotalLabel;

        public TransactionReportForm(List<Transaction> transactions)
        {
            Text = "All Transactions Report";
            StartPosition = FormStartPosition.CenterParent;
            Width = 900;
            Height = 650;
            BackColor = Color.FromArgb(245, 245, 248);

            var titleLabel = new Label
            {
                Text = "Transactions Report",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(3, 53, 44),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };

            reportGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            reportGrid.Columns.Add("TransactionId", "Transaction ID");
            reportGrid.Columns.Add("TransactionDate", "Transaction Date/Time");
            reportGrid.Columns.Add("TotalAmount", "Total Amount");

            foreach (var tx in transactions)
            {
                reportGrid.Rows.Add(
                    tx.TransactionId,
                    tx.TransactionDate.ToString("yyyy-MM-dd HH:mm:ss"),
                    $"P{tx.TotalAmount:F2}");
            }

            decimal grandTotal = transactions.Sum(t => t.TotalAmount);
            grandTotalLabel = new Label
            {
                Text = $"Grand Total: P{grandTotal:F2}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(3, 53, 44),
                Dock = DockStyle.Bottom,
                Height = 45,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 20, 0),
                BackColor = Color.FromArgb(245, 245, 248)
            };

            var closeButton = new Button
            {
                Text = "Close",
                Dock = DockStyle.Bottom,
                Height = 36,
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.Click += (s, e) => Close();

            Controls.Add(reportGrid);
            Controls.Add(grandTotalLabel);
            Controls.Add(closeButton);
            Controls.Add(titleLabel);
        }
    }
}
