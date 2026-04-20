using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StarBuko
{
    [ToolboxItem(true)]
    public partial class CustomControl1 : UserControl
    {
        private Image _productImage;
        private string _productName = "Product Name";
        private decimal _price = 0m;

        public event EventHandler ProductClicked;

        public CustomControl1()
        {
            InitializeComponent();

            // Set border style and background color
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = Color.FromArgb(3, 53, 44);

            // Subscribe to click events on all child controls
            this.Click += CustomControl1_Click;
            pictureBox1.Click += CustomControl1_Click;
            productName.Click += CustomControl1_Click;
            price.Click += CustomControl1_Click;
        }

        private void CustomControl1_Click(object sender, EventArgs e)
        {
            ProductClicked?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AdjustLayout();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AdjustLayout();
        }

        private void AdjustLayout()
        {
            // Calculate proportional sizes based on control height
            float imageSize = Math.Max(80, Math.Min(this.Height - 30, 200));
            float nameFontSize = Math.Max(8, this.Height / 15);
            float priceFontSize = Math.Max(10, this.Height / 12);

            // Adjust picture box
            pictureBox1.Size = new Size((int)imageSize, (int)imageSize);
            pictureBox1.Location = new Point(10, (this.Height - (int)imageSize) / 2);

            // Adjust product name label (right-aligned, supports 2 lines)
            productName.Location = new Point((int)imageSize + 20, 10);
            productName.Size = new Size(this.Width - (int)imageSize - 40, (int)(this.Height * 0.6));
            productName.TextAlign = ContentAlignment.TopRight;
            try { productName.Font = new Font("Segoe UI", nameFontSize, FontStyle.Bold); }
            catch { }

            // Adjust price label (right-aligned)
            price.Location = new Point((int)imageSize + 20, (int)(this.Height * 0.55));
            price.Size = new Size(this.Width - (int)imageSize - 40, (int)(this.Height * 0.4));
            price.TextAlign = ContentAlignment.BottomRight;
            try { price.Font = new Font("Segoe UI", priceFontSize, FontStyle.Bold); }
            catch { }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Browsable(true)]
        [Category("Product")]
        [Description("The product image to display")]
        public Image ProductImage
        {
            get { return _productImage; }
            set
            {
                _productImage = value;
                pictureBox1.Image = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Browsable(true)]
        [Category("Product")]
        [Description("The product name")]
        public string ProductName
        {
            get { return _productName; }
            set
            {
                _productName = value;
                productName.Text = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Browsable(true)]
        [Category("Product")]
        [Description("The product price")]
        public decimal Price
        {
            get { return _price; }
            set
            {
                _price = value;
                price.Text = $"₱{value:F2}";
            }
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }

        private void productName_Click(object sender, EventArgs e)
        {

        }
    }
}
