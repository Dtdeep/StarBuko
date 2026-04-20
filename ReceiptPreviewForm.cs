using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace StarBuko
{
    public class ReceiptPreviewForm : Form
    {
        private readonly PrintDocument printDocument;
        private readonly PrintPreviewControl previewControl;
        private readonly Button printButton;
        private readonly Button closeButton;

        public ReceiptPreviewForm()
        {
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
            // Intentionally blank receipt content for now.
            // This keeps the page printable and ready for later content mapping.
            using var brush = new SolidBrush(Color.White);
            e.Graphics.FillRectangle(brush, e.MarginBounds);
            e.HasMorePages = false;
        }
    }
}
