namespace StarBuko
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            label1 = new Label();
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            productNameCol = new DataGridViewTextBoxColumn();
            qtyCol = new DataGridViewTextBoxColumn();
            priceCol = new DataGridViewTextBoxColumn();
            totalPriceCol = new DataGridViewTextBoxColumn();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            amountTenderedInput = new TextBox();
            totalAmountPriceNumber = new Label();
            changePriceNumber = new Label();
            addNewTransactionBtn = new Button();
            addProductBtn = new Button();
            logoutBtn = new Button();
            generateReportBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(3, 53, 44);
            label1.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(22, 9);
            label1.Name = "label1";
            label1.Size = new Size(400, 85);
            label1.TabIndex = 0;
            label1.Text = "StarBuko";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.AutoScroll = true;
            panel1.BackColor = Color.FromArgb(15, 70, 60);
            panel1.Location = new Point(22, 97);
            panel1.Name = "panel1";
            panel1.Size = new Size(627, 617);
            panel1.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle4.BackColor = Color.FromArgb(250, 250, 252);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.FromArgb(245, 245, 248);
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(3, 53, 44);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { productNameCol, qtyCol, priceCol, totalPriceCol });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(3, 53, 44);
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle6;
            dataGridView1.GridColor = Color.FromArgb(200, 200, 200);
            dataGridView1.Location = new Point(687, 97);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(834, 709);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // productNameCol
            // 
            productNameCol.FillWeight = 50F;
            productNameCol.HeaderText = "Product Name";
            productNameCol.MinimumWidth = 8;
            productNameCol.Name = "productNameCol";
            // 
            // qtyCol
            // 
            qtyCol.FillWeight = 15F;
            qtyCol.HeaderText = "Qty";
            qtyCol.MinimumWidth = 8;
            qtyCol.Name = "qtyCol";
            // 
            // priceCol
            // 
            priceCol.FillWeight = 17.5F;
            priceCol.HeaderText = "Price";
            priceCol.MinimumWidth = 8;
            priceCol.Name = "priceCol";
            // 
            // totalPriceCol
            // 
            totalPriceCol.FillWeight = 17.5F;
            totalPriceCol.HeaderText = "Total Price";
            totalPriceCol.MinimumWidth = 8;
            totalPriceCol.Name = "totalPriceCol";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(3, 53, 44);
            label2.Location = new Point(816, 898);
            label2.Name = "label2";
            label2.Size = new Size(181, 28);
            label2.TabIndex = 3;
            label2.Text = "Amount Tendered";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(3, 53, 44);
            label3.Location = new Point(816, 843);
            label3.Name = "label3";
            label3.Size = new Size(141, 28);
            label3.TabIndex = 3;
            label3.Text = "Total Amount";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(3, 53, 44);
            label4.Location = new Point(816, 942);
            label4.Name = "label4";
            label4.Size = new Size(82, 28);
            label4.TabIndex = 4;
            label4.Text = "Change";
            // 
            // amountTenderedInput
            // 
            amountTenderedInput.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            amountTenderedInput.Location = new Point(1044, 898);
            amountTenderedInput.Name = "amountTenderedInput";
            amountTenderedInput.Size = new Size(477, 31);
            amountTenderedInput.TabIndex = 5;
            // 
            // totalAmountPriceNumber
            // 
            totalAmountPriceNumber.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            totalAmountPriceNumber.AutoSize = true;
            totalAmountPriceNumber.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            totalAmountPriceNumber.ForeColor = Color.FromArgb(76, 175, 80);
            totalAmountPriceNumber.Location = new Point(1415, 843);
            totalAmountPriceNumber.Name = "totalAmountPriceNumber";
            totalAmountPriceNumber.Size = new Size(106, 38);
            totalAmountPriceNumber.TabIndex = 6;
            totalAmountPriceNumber.Text = "P00.00";
            // 
            // changePriceNumber
            // 
            changePriceNumber.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            changePriceNumber.AutoSize = true;
            changePriceNumber.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            changePriceNumber.ForeColor = Color.FromArgb(76, 175, 80);
            changePriceNumber.Location = new Point(1416, 942);
            changePriceNumber.Name = "changePriceNumber";
            changePriceNumber.Size = new Size(106, 38);
            changePriceNumber.TabIndex = 7;
            changePriceNumber.Text = "P00.00";
            // 
            // addNewTransactionBtn
            // 
            addNewTransactionBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addNewTransactionBtn.BackColor = Color.FromArgb(76, 175, 80);
            addNewTransactionBtn.FlatAppearance.BorderSize = 0;
            addNewTransactionBtn.FlatStyle = FlatStyle.Flat;
            addNewTransactionBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            addNewTransactionBtn.ForeColor = Color.White;
            addNewTransactionBtn.Location = new Point(419, 758);
            addNewTransactionBtn.Name = "addNewTransactionBtn";
            addNewTransactionBtn.Size = new Size(230, 34);
            addNewTransactionBtn.TabIndex = 8;
            addNewTransactionBtn.Text = "Add New Transaction";
            addNewTransactionBtn.UseVisualStyleBackColor = false;
            addNewTransactionBtn.Click += AddNewTransactionBtn_Click;
            // 
            // addProductBtn
            // 
            addProductBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addProductBtn.BackColor = Color.FromArgb(3, 53, 44);
            addProductBtn.FlatAppearance.BorderSize = 0;
            addProductBtn.FlatStyle = FlatStyle.Flat;
            addProductBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            addProductBtn.ForeColor = Color.White;
            addProductBtn.Location = new Point(22, 758);
            addProductBtn.Name = "addProductBtn";
            addProductBtn.Size = new Size(230, 34);
            addProductBtn.TabIndex = 9;
            addProductBtn.Text = "Add Product (Admin)";
            addProductBtn.UseVisualStyleBackColor = false;
            addProductBtn.Visible = false;
            addProductBtn.Click += AddProductBtn_Click;
            // 
            // logoutBtn
            // 
            logoutBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            logoutBtn.BackColor = Color.FromArgb(244, 67, 54);
            logoutBtn.FlatAppearance.BorderSize = 0;
            logoutBtn.FlatStyle = FlatStyle.Flat;
            logoutBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            logoutBtn.ForeColor = Color.White;
            logoutBtn.Location = new Point(1385, 20);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(169, 40);
            logoutBtn.TabIndex = 10;
            logoutBtn.Text = "Logout";
            logoutBtn.UseVisualStyleBackColor = false;
            logoutBtn.Click += LogoutBtn_Click;
            // 
            // generateReportBtn
            // 
            generateReportBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            generateReportBtn.BackColor = Color.FromArgb(3, 53, 44);
            generateReportBtn.FlatAppearance.BorderSize = 0;
            generateReportBtn.FlatStyle = FlatStyle.Flat;
            generateReportBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            generateReportBtn.ForeColor = Color.White;
            generateReportBtn.Location = new Point(1200, 20);
            generateReportBtn.Name = "generateReportBtn";
            generateReportBtn.Size = new Size(169, 40);
            generateReportBtn.TabIndex = 11;
            generateReportBtn.Text = "Generate Report";
            generateReportBtn.UseVisualStyleBackColor = false;
            generateReportBtn.Click += GenerateReportBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 248);
            ClientSize = new Size(1574, 1018);
            Controls.Add(generateReportBtn);
            Controls.Add(logoutBtn);
            Controls.Add(addProductBtn);
            Controls.Add(addNewTransactionBtn);
            Controls.Add(changePriceNumber);
            Controls.Add(totalAmountPriceNumber);
            Controls.Add(amountTenderedInput);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "StarBuko - POS System";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private DataGridView dataGridView1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox amountTenderedInput;
        private Label totalAmountPriceNumber;
        private Label changePriceNumber;
        private DataGridViewTextBoxColumn productNameCol;
        private DataGridViewTextBoxColumn qtyCol;
        private DataGridViewTextBoxColumn priceCol;
        private DataGridViewTextBoxColumn totalPriceCol;
        private Button addNewTransactionBtn;
        private Button addProductBtn;
        private Button logoutBtn;
        private Button generateReportBtn;
    }
}
