using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StarBuko
{
    public partial class Form1 : Form
    {
        private List<CustomControl1> productControls;
        private List<Product> products;
        private ProductRepository productRepository;
        private TransactionRepository transactionRepository;
        private User currentUser;
        private const int PRODUCTS_PER_ROW = 2;
        private const int CONTROL_WIDTH = 301;
        private const int CONTROL_HEIGHT = 134;
        private const int PADDING = 7;

        public Form1()
        {
            InitializeComponent();
            productRepository = new ProductRepository();
            transactionRepository = new TransactionRepository();
            productControls = new List<CustomControl1>();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Show login form first
            LoginForm loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                currentUser = loginForm.AuthenticatedUser;
                UpdateUIForUser();
                LoadProductsFromDatabase();
                CreateProductControls();
                SubscribeToProductClicks();
                SubscribeToAmountTenderedInput();
                SubscribeToAddNewTransactionButton();
            }
            else
            {
                Application.Exit();
            }
        }

        private void UpdateUIForUser()
        {
            // Add welcome message
            this.Text = $"StarBuko POS - Welcome {currentUser.FullName}!";

            // Show/hide admin features based on role
            if (currentUser.Role == "Administrator")
            {
                addProductBtn.Visible = true;
            }
            else
            {
                addProductBtn.Visible = false;
            }
        }

        private void LoadProductsFromDatabase()
        {
            products = productRepository.GetAllProducts();
        }

        private void CreateProductControls()
        {
            string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "images");
            string basePathNormalized = Path.GetFullPath(basePath);

            int row = 0;
            int col = 0;

            foreach (Product product in products)
            {
                CustomControl1 control = new CustomControl1();
                control.ProductName = product.ProductName;
                control.Price = product.Price;

                try
                {
                    control.ProductImage = Image.FromFile(Path.Combine(basePathNormalized, product.ImagePath));
                }
                catch
                {
                    // Image not found - continue with no image
                }

                control.BackColor = Color.FromArgb(3, 53, 44);
                control.BorderStyle = BorderStyle.FixedSingle;
                control.MinimumSize = new Size(250, 100);
                control.Size = new Size(CONTROL_WIDTH, CONTROL_HEIGHT);

                int x = PADDING + (col * (CONTROL_WIDTH + PADDING));
                int y = PADDING + (row * (CONTROL_HEIGHT + PADDING));
                control.Location = new Point(x, y);

                panel1.Controls.Add(control);
                productControls.Add(control);

                col++;
                if (col >= PRODUCTS_PER_ROW)
                {
                    col = 0;
                    row++;
                }
            }
        }

        private void SubscribeToProductClicks()
        {
            foreach (var control in productControls)
            {
                control.ProductClicked += (s, e) => AddProductToGrid((CustomControl1)s);
            }
        }

        private void SubscribeToAmountTenderedInput()
        {
            amountTenderedInput.TextChanged += AmountTenderedInput_TextChanged;
        }

        private void SubscribeToAddNewTransactionButton()
        {
            addNewTransactionBtn.Click += AddNewTransactionBtn_Click;
            addNewTransactionBtn.Enabled = false;
        }

        private void AmountTenderedInput_TextChanged(object sender, EventArgs e)
        {
            CalculateChange();
        }

        private void AddNewTransactionBtn_Click(object sender, EventArgs e)
        {
            if (SaveTransaction())
            {
                NewTransaction();
            }
        }

        private bool HasCartItems()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow && row.Cells[0].Value != null)
                {
                    return true;
                }
            }
            return false;
        }

        private bool SaveTransaction()
        {
            try
            {
                if (!HasCartItems())
                {
                    return false;
                }

                // Calculate total from grid directly instead of parsing label
                decimal totalAmount = 0;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    if (row.Cells[3].Value != null && decimal.TryParse(row.Cells[3].Value.ToString(), out decimal rowTotal))
                    {
                        totalAmount += rowTotal;
                    }
                }

                if (totalAmount == 0)
                {
                    MessageBox.Show("Total amount is 0. Please check your items.", "Invalid Total", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                string amountText = amountTenderedInput.Text.Trim();
                if (string.IsNullOrWhiteSpace(amountText))
                {
                    MessageBox.Show("Please enter the amount tendered.", "Amount Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (!decimal.TryParse(amountText, out decimal amountTendered))
                {
                    MessageBox.Show("Amount tendered must be a valid number.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (amountTendered < totalAmount)
                {
                    MessageBox.Show("Amount tendered is less than the total amount.", "Insufficient Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Create transaction object
                Transaction transaction = new Transaction
                {
                    CashierId = currentUser.UserId,
                    TotalAmount = totalAmount,
                    AmountTendered = amountTendered,
                    ChangeAmount = amountTendered - totalAmount
                };

                // Add items to transaction
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    if (row.Cells[0].Value != null)
                    {
                        string productName = row.Cells[0].Value.ToString();
                        string cupSize = "Regular";

                        if (productName.Contains("("))
                        {
                            int startIdx = productName.IndexOf("(") + 1;
                            int endIdx = productName.IndexOf(")");
                            cupSize = productName.Substring(startIdx, endIdx - startIdx);
                            productName = productName.Substring(0, productName.IndexOf("(")).Trim();
                        }

                        var product = products.Find(p => p.ProductName == productName);
                        if (product != null)
                        {
                            int quantity = int.Parse(row.Cells[1].Value.ToString());
                            decimal unitPrice = decimal.Parse(row.Cells[2].Value.ToString());
                            decimal rowTotal = decimal.Parse(row.Cells[3].Value.ToString());

                            transaction.Items.Add(new TransactionItem(product.ProductId, quantity, unitPrice, cupSize)
                            {
                                TotalPrice = rowTotal
                            });
                        }
                    }
                }

                if (transaction.Items.Count == 0)
                {
                    return false;
                }

                if (transactionRepository.SaveTransaction(transaction))
                {
                    string changeText = changePriceNumber.Text;
                    MessageBox.Show($"Transaction saved successfully!\n\nCashier: {currentUser.FullName}\nTotal: ₱{totalAmount:F2}\nChange: {changeText}",
                        "Transaction Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    try
                    {
                        using (var receiptPreview = new ReceiptPreviewForm(transaction, currentUser, products))
                        {
                            receiptPreview.ShowDialog(this);
                        }
                    }
                    catch (Exception previewEx)
                    {
                        MessageBox.Show($"Receipt preview could not be opened: {previewEx.Message}", "Receipt Preview", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    return true;
                }

                MessageBox.Show("Failed to save transaction. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving transaction: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void NewTransaction()
        {
            dataGridView1.Rows.Clear();
            totalAmountPriceNumber.Text = "P0.00";
            amountTenderedInput.Clear();
            changePriceNumber.Text = "P0.00";
            addNewTransactionBtn.Enabled = false;
        }

        private void CalculateChange()
        {
            string totalText = totalAmountPriceNumber.Text.Replace("P", "").Trim();
            string amountText = amountTenderedInput.Text.Trim();

            if (decimal.TryParse(totalText, out decimal totalAmount) && decimal.TryParse(amountText, out decimal amountTendered))
            {
                decimal change = amountTendered - totalAmount;
                changePriceNumber.Text = $"P{change:F2}";
            }
            else
            {
                changePriceNumber.Text = "P0.00";
            }
        }

        private void AddProductToGrid(CustomControl1 control)
        {
            string productName = control.ProductName;
            decimal price = control.Price;

            string cupSize = ShowSizeSelectionPopup(productName);
            decimal cupSizePrice = 0;

            if (cupSize != "Regular")
            {
                productName = $"{productName} ({cupSize})";
                cupSizePrice = cupSize == "Grande" ? 20 : 30;
                price += cupSizePrice;
            }

            bool found = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == productName)
                {
                    int qty = int.Parse(row.Cells[1].Value.ToString());
                    qty++;
                    row.Cells[1].Value = qty;

                    decimal totalPrice = qty * price;
                    row.Cells[3].Value = totalPrice.ToString("F2");

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                dataGridView1.Rows.Add(productName, 1, price.ToString("F2"), price.ToString("F2"));
            }

            UpdateTotalAmount();
            addNewTransactionBtn.Enabled = HasCartItems();
        }

        private string ShowSizeSelectionPopup(string productName)
        {
            var result = MessageBox.Show(
                $"Choose Cup Size for {productName}:\n" +
                "Yes for Grande (+P20), " +
                "No for Venti (+P30), " +
                "Cancel for Regular",
                "Select Cup Size",
                MessageBoxButtons.YesNoCancel
            );

            if (result == DialogResult.Yes)
                return "Grande";
            if (result == DialogResult.No)
                return "Venti";

            return "Regular";
        }

        private void UpdateTotalAmount()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[3].Value != null && decimal.TryParse(row.Cells[3].Value.ToString(), out decimal totalPrice))
                {
                    total += totalPrice;
                }
            }
            totalAmountPriceNumber.Text = $"P{total:F2}";
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void customControl14_Load(object sender, EventArgs e) { }

        private void AddProductBtn_Click(object sender, EventArgs e)
        {
            AddProductForm addProductForm = new AddProductForm();
            
            if (addProductForm.ShowDialog() == DialogResult.OK)
            {
                string productName = addProductForm.ProductName;
                decimal productPrice = addProductForm.ProductPrice;
                string imagePath = addProductForm.ImagePath;

                // Add to database
                if (productRepository.AddProduct(productName, productPrice, imagePath))
                {
                    MessageBox.Show($"Product '{productName}' added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Reload products and refresh UI
                    LoadProductsFromDatabase();
                    
                    // Clear existing controls
                    panel1.Controls.Clear();
                    productControls.Clear();
                    
                    // Recreate product controls
                    CreateProductControls();
                    SubscribeToProductClicks();
                }
                else
                {
                    MessageBox.Show("Failed to add product. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            // Confirm logout
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                // Clear the current form
                this.Hide();
                
                // Clear all data
                dataGridView1.Rows.Clear();
                panel1.Controls.Clear();
                productControls.Clear();
                products.Clear();
                
                // Show login form
                LoginForm loginForm = new LoginForm();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // User logged back in
                    currentUser = loginForm.AuthenticatedUser;
                    UpdateUIForUser();
                    LoadProductsFromDatabase();
                    CreateProductControls();
                    SubscribeToProductClicks();
                    
                    // Show the form again
                    this.Show();
                }
                else
                {
                    // User cancelled login, exit application
                    Application.Exit();
                }
            }
        }

        private void GenerateReportBtn_Click(object sender, EventArgs e)
        {
            var transactions = transactionRepository.GetAllTransactions();
            using var reportForm = new TransactionReportForm(transactions);
            reportForm.ShowDialog(this);
        }
    }
}