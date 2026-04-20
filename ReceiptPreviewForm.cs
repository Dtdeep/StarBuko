using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace StarBuko
{
    public class ReceiptPreviewForm : Form
    {
        private readonly PrintDocument printDocument;
        private readonly PrintPreviewControl previewControl;
        private readonly Button printButton;
        private readonly Button closeButton;

        private readonly Transaction transaction;
        private readonly User cashier;
        private readonly Dictionary<int, Product> productById;

        public ReceiptPreviewForm(Transaction transaction, User cashier, IEnumerable<Product> products)
        {
            this.transaction = transaction;
            this.cashier = cashier;
            productById = products.ToDictionary(p => p.ProductId, p => p);

            Text = "Transaction Receipt";
            StartPosition = FormStartPosition.CenterParent;
            Width = 900;
            Height = 700;

            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;

            previewControl = new PrintPreviewControl
            {
                Dock = DockStyle.Fill,
                Document = printDocument,
                Zoom = 1.0
            };

            printButton = new Button
            {
                Text = "Print",
                Width = 100,
                Height = 34,
                Left = 10,
                Top = 8
            };
            printButton.Click += PrintButton_Click;

            closeButton = new Button
            {
                Text = "Close",
                Width = 100,
                Height = 34,
                Left = 120,
                Top = 8
            };
            closeButton.Click += (s, e) => Close();

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50
            };
            topPanel.Controls.Add(printButton);
            topPanel.Controls.Add(closeButton);

            Controls.Add(previewControl);
            Controls.Add(topPanel);
        }

        private void PrintButton_Click(object? sender, EventArgs e)
        {
            using var printDialog = new PrintDialog
            {
                Document = printDocument,
                UseEXDialog = true
            };

            if (printDialog.ShowDialog(this) == DialogResult.OK)
            {
                printDocument.Print();
            }
        }

        private void PrintDocument_PrintPage(object? sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle m = e.MarginBounds;

            using Font titleFont = new Font("Consolas", 14, FontStyle.Bold);
            using Font bodyFont = new Font("Consolas", 10, FontStyle.Regular);
            using Font boldFont = new Font("Consolas", 10, FontStyle.Bold);
            using Font footerFont = new Font("Consolas", 13, FontStyle.Bold);
            using StringFormat center = new StringFormat { Alignment = StringAlignment.Center };
            using Pen dashPen = new Pen(Color.Black);

            int y = m.Top;
            int lineHeight = bodyFont.Height + 3;

            // Header
            g.DrawString("CASH RECEIPT", titleFont, Brushes.Black, new RectangleF(m.Left, y, m.Width, titleFont.Height + 4), center);
            y += titleFont.Height + 12;

            g.DrawString($"Transaction ID: {transaction.TransactionId}", bodyFont, Brushes.Black, m.Left, y);
            y += lineHeight;
            g.DrawString($"Date/Time: {transaction.TransactionDate:yyyy-MM-dd HH:mm:ss}", bodyFont, Brushes.Black, m.Left, y);
            y += lineHeight;
            g.DrawString($"Cashier: {cashier.FullName}", bodyFont, Brushes.Black, m.Left, y);
            y += lineHeight;

            g.DrawLine(dashPen, m.Left, y, m.Right, y);
            y += 6;

            // Column headers
            g.DrawString("Item", boldFont, Brushes.Black, m.Left, y);
            g.DrawString("Qty", boldFont, Brushes.Black, m.Left + (int)(m.Width * 0.55), y);
            g.DrawString("Price", boldFont, Brushes.Black, m.Left + (int)(m.Width * 0.7), y);
            g.DrawString("Total", boldFont, Brushes.Black, m.Left + (int)(m.Width * 0.84), y);
            y += lineHeight;
            g.DrawLine(dashPen, m.Left, y, m.Right, y);
            y += 6;

            // Items
            foreach (var item in transaction.Items)
            {
                string itemName = productById.TryGetValue(item.ProductId, out var p) ? p.ProductName : $"Product #{item.ProductId}";
                if (!string.Equals(item.CupSize, "Regular", StringComparison.OrdinalIgnoreCase))
                {
                    itemName += $" ({item.CupSize})";
                }

                string shortName = itemName.Length > 24 ? itemName[..24] : itemName;

                g.DrawString(shortName, bodyFont, Brushes.Black, m.Left, y);
                g.DrawString(item.Quantity.ToString(), bodyFont, Brushes.Black, m.Left + (int)(m.Width * 0.55), y);
                g.DrawString(item.UnitPrice.ToString("F2"), bodyFont, Brushes.Black, m.Left + (int)(m.Width * 0.7), y);
                g.DrawString(item.TotalPrice.ToString("F2"), bodyFont, Brushes.Black, m.Left + (int)(m.Width * 0.84), y);
                y += lineHeight;
            }

            y += 4;
            g.DrawLine(dashPen, m.Left, y, m.Right, y);
            y += 8;

            g.DrawString("TOTAL", boldFont, Brushes.Black, m.Left, y);
            g.DrawString(transaction.TotalAmount.ToString("F2"), boldFont, Brushes.Black, m.Left + (int)(m.Width * 0.84), y);
            y += lineHeight;

            g.DrawString("AMOUNT TENDERED", bodyFont, Brushes.Black, m.Left, y);
            g.DrawString(transaction.AmountTendered.ToString("F2"), bodyFont, Brushes.Black, m.Left + (int)(m.Width * 0.84), y);
            y += lineHeight;

            g.DrawString("CHANGE", bodyFont, Brushes.Black, m.Left, y);
            g.DrawString(transaction.ChangeAmount.ToString("F2"), bodyFont, Brushes.Black, m.Left + (int)(m.Width * 0.84), y);
            y += lineHeight + 8;

            g.DrawLine(dashPen, m.Left, y, m.Right, y);
            y += 14;

            g.DrawString("THANK YOU", footerFont, Brushes.Black, new RectangleF(m.Left, y, m.Width, footerFont.Height + 2), center);

            e.HasMorePages = false;
        }
    }
}
