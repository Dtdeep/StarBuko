namespace StarBuko
{
    partial class CustomControl1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            productName = new Label();
            price = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // productName
            // 
            productName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            productName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            productName.ForeColor = Color.White;
            productName.Location = new Point(175, 20);
            productName.Name = "productName";
            productName.Size = new Size(300, 90);
            productName.TabIndex = 0;
            productName.Text = "Product Name";
            productName.TextAlign = ContentAlignment.TopRight;
            productName.Click += productName_Click;
            // 
            // price
            // 
            price.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            price.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            price.ForeColor = Color.FromArgb(76, 175, 80);
            price.Location = new Point(175, 115);
            price.Name = "price";
            price.Size = new Size(300, 50);
            price.TabIndex = 1;
            price.Text = "₱0.00";
            price.TextAlign = ContentAlignment.BottomRight;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pictureBox1.Location = new Point(15, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // CustomControl1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(3, 53, 44);
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(price);
            Controls.Add(productName);
            Controls.Add(pictureBox1);
            MinimumSize = new Size(250, 100);
            Name = "CustomControl1";
            Size = new Size(500, 180);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label productName;
        private Label price;
        private PictureBox pictureBox1;
    }
}
