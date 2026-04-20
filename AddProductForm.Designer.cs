namespace StarBuko
{
    partial class AddProductForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            titleLabel = new Label();
            productNameLabel = new Label();
            productNameInput = new TextBox();
            productPriceLabel = new Label();
            productPriceInput = new TextBox();
            imageLabel = new Label();
            browseImageButton = new Button();
            imagePreviewBox = new PictureBox();
            imagePathLabel = new Label();
            saveButton = new Button();
            cancelButton = new Button();
            ((System.ComponentModel.ISupportInitialize)imagePreviewBox).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.BackColor = Color.FromArgb(3, 53, 44);
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(0, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Padding = new Padding(20);
            titleLabel.Size = new Size(328, 85);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Add New Product";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // productNameLabel
            // 
            productNameLabel.AutoSize = true;
            productNameLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            productNameLabel.ForeColor = Color.FromArgb(3, 53, 44);
            productNameLabel.Location = new Point(20, 95);
            productNameLabel.Name = "productNameLabel";
            productNameLabel.Size = new Size(153, 28);
            productNameLabel.TabIndex = 1;
            productNameLabel.Text = "Product Name:";
            // 
            // productNameInput
            // 
            productNameInput.BorderStyle = BorderStyle.FixedSingle;
            productNameInput.Font = new Font("Segoe UI", 10F);
            productNameInput.Location = new Point(20, 123);
            productNameInput.Name = "productNameInput";
            productNameInput.Size = new Size(350, 34);
            productNameInput.TabIndex = 2;
            // 
            // productPriceLabel
            // 
            productPriceLabel.AutoSize = true;
            productPriceLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            productPriceLabel.ForeColor = Color.FromArgb(3, 53, 44);
            productPriceLabel.Location = new Point(20, 170);
            productPriceLabel.Name = "productPriceLabel";
            productPriceLabel.Size = new Size(144, 28);
            productPriceLabel.TabIndex = 3;
            productPriceLabel.Text = "Product Price:";
            // 
            // productPriceInput
            // 
            productPriceInput.BorderStyle = BorderStyle.FixedSingle;
            productPriceInput.Font = new Font("Segoe UI", 10F);
            productPriceInput.Location = new Point(20, 198);
            productPriceInput.Name = "productPriceInput";
            productPriceInput.Size = new Size(350, 34);
            productPriceInput.TabIndex = 4;
            // 
            // imageLabel
            // 
            imageLabel.AutoSize = true;
            imageLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            imageLabel.ForeColor = Color.FromArgb(3, 53, 44);
            imageLabel.Location = new Point(20, 245);
            imageLabel.Name = "imageLabel";
            imageLabel.Size = new Size(155, 28);
            imageLabel.TabIndex = 5;
            imageLabel.Text = "Product Image:";
            // 
            // browseImageButton
            // 
            browseImageButton.BackColor = Color.FromArgb(3, 53, 44);
            browseImageButton.FlatAppearance.BorderSize = 0;
            browseImageButton.FlatStyle = FlatStyle.Flat;
            browseImageButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            browseImageButton.ForeColor = Color.White;
            browseImageButton.Location = new Point(20, 273);
            browseImageButton.Name = "browseImageButton";
            browseImageButton.Size = new Size(140, 40);
            browseImageButton.TabIndex = 6;
            browseImageButton.Text = "Browse Image";
            browseImageButton.UseVisualStyleBackColor = false;
            browseImageButton.Click += BrowseImageButton_Click;
            // 
            // imagePreviewBox
            // 
            imagePreviewBox.BorderStyle = BorderStyle.FixedSingle;
            imagePreviewBox.Location = new Point(420, 95);
            imagePreviewBox.Name = "imagePreviewBox";
            imagePreviewBox.Size = new Size(200, 218);
            imagePreviewBox.SizeMode = PictureBoxSizeMode.Zoom;
            imagePreviewBox.TabIndex = 8;
            imagePreviewBox.TabStop = false;
            // 
            // imagePathLabel
            // 
            imagePathLabel.AutoSize = true;
            imagePathLabel.Font = new Font("Segoe UI", 9F);
            imagePathLabel.ForeColor = Color.Gray;
            imagePathLabel.Location = new Point(170, 288);
            imagePathLabel.Name = "imagePathLabel";
            imagePathLabel.Size = new Size(159, 25);
            imagePathLabel.TabIndex = 7;
            imagePathLabel.Text = "No image selected";
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(76, 175, 80);
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(20, 335);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(140, 40);
            saveButton.TabIndex = 9;
            saveButton.Text = "Save Product";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += SaveButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.FromArgb(244, 67, 54);
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cancelButton.ForeColor = Color.White;
            cancelButton.Location = new Point(180, 335);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(140, 40);
            cancelButton.TabIndex = 10;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += CancelButton_Click;
            // 
            // AddProductForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 248);
            ClientSize = new Size(650, 420);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            Controls.Add(imagePreviewBox);
            Controls.Add(imagePathLabel);
            Controls.Add(browseImageButton);
            Controls.Add(imageLabel);
            Controls.Add(productPriceInput);
            Controls.Add(productPriceLabel);
            Controls.Add(productNameInput);
            Controls.Add(productNameLabel);
            Controls.Add(titleLabel);
            Name = "AddProductForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Product";
            ((System.ComponentModel.ISupportInitialize)imagePreviewBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label productNameLabel;
        private System.Windows.Forms.TextBox productNameInput;
        private System.Windows.Forms.Label productPriceLabel;
        private System.Windows.Forms.TextBox productPriceInput;
        private System.Windows.Forms.Label imageLabel;
        private System.Windows.Forms.Button browseImageButton;
        private System.Windows.Forms.PictureBox imagePreviewBox;
        private System.Windows.Forms.Label imagePathLabel;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
