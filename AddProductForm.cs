using System;
using System.Drawing;
using System.Windows.Forms;

namespace StarBuko
{
    public partial class AddProductForm : Form
    {
        public string ProductName { get; private set; }
        public decimal ProductPrice { get; private set; }
        public string ImagePath { get; private set; }

        public AddProductForm()
        {
            InitializeComponent();
        }

        private void BrowseImageButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Select Product Image";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ImagePath = openFileDialog.FileName;
                    imagePreviewBox.Image = Image.FromFile(ImagePath);
                    imagePathLabel.Text = $"Selected: {System.IO.Path.GetFileName(ImagePath)}";
                }
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(productNameInput.Text))
            {
                MessageBox.Show("Please enter a product name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(productPriceInput.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(ImagePath))
            {
                MessageBox.Show("Please select a product image.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Set properties
            ProductName = productNameInput.Text.Trim();
            ProductPrice = price;

            // Copy image to application folder
            string imagesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "images");
            string imagesFolderNormalized = System.IO.Path.GetFullPath(imagesFolder);

            if (!System.IO.Directory.Exists(imagesFolderNormalized))
            {
                System.IO.Directory.CreateDirectory(imagesFolderNormalized);
            }

            string fileName = System.IO.Path.GetFileName(ImagePath);
            string destinationPath = System.IO.Path.Combine(imagesFolderNormalized, fileName);

            try
            {
                System.IO.File.Copy(ImagePath, destinationPath, true);
                ImagePath = fileName; // Store only filename, not full path
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
