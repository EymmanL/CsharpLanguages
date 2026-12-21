namespace UrbanSilogRemake
{
    partial class ProductEntryForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel formHeaderPanel = null!;
        private Label formHeadingLabel = null!;
        private Label helpLabel = null!;
        private Label productNameLabel = null!;
        private TextBox productNameTextBox = null!;
        private Label descriptionLabel = null!;
        private TextBox descriptionTextBox = null!;
        private Label categoryLabel = null!;
        private ComboBox categoryComboBox = null!;
        private Label priceLabel = null!;
        private NumericUpDown priceNumericUpDown = null!;
        private Label stockLabel = null!;
        private NumericUpDown stockNumericUpDown = null!;
        private Label reorderLabel = null!;
        private NumericUpDown reorderNumericUpDown = null!;
        private Button saveButton = null!;
        private Button cancelButton = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            formHeaderPanel = new Panel();
            formHeadingLabel = new Label();
            helpLabel = new Label();
            productNameLabel = new Label();
            productNameTextBox = new TextBox();
            descriptionLabel = new Label();
            descriptionTextBox = new TextBox();
            categoryLabel = new Label();
            categoryComboBox = new ComboBox();
            priceLabel = new Label();
            priceNumericUpDown = new NumericUpDown();
            stockLabel = new Label();
            stockNumericUpDown = new NumericUpDown();
            reorderLabel = new Label();
            reorderNumericUpDown = new NumericUpDown();
            saveButton = new Button();
            cancelButton = new Button();
            formHeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)priceNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)stockNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)reorderNumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // formHeaderPanel
            // 
            formHeaderPanel.BackColor = Color.FromArgb(31, 83, 106);
            formHeaderPanel.Controls.Add(formHeadingLabel);
            formHeaderPanel.Dock = DockStyle.Top;
            formHeaderPanel.Location = new Point(0, 0);
            formHeaderPanel.Name = "formHeaderPanel";
            formHeaderPanel.Size = new Size(480, 48);
            formHeaderPanel.TabIndex = 0;
            // 
            // formHeadingLabel
            // 
            formHeadingLabel.Dock = DockStyle.Fill;
            formHeadingLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            formHeadingLabel.ForeColor = Color.White;
            formHeadingLabel.Location = new Point(0, 0);
            formHeadingLabel.Name = "formHeadingLabel";
            formHeadingLabel.Padding = new Padding(18, 0, 0, 0);
            formHeadingLabel.Size = new Size(480, 48);
            formHeadingLabel.TabIndex = 0;
            formHeadingLabel.Text = "Add Product";
            formHeadingLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // helpLabel
            // 
            helpLabel.ForeColor = Color.FromArgb(83, 101, 108);
            helpLabel.Location = new Point(24, 58);
            helpLabel.Name = "helpLabel";
            helpLabel.Size = new Size(432, 35);
            helpLabel.TabIndex = 1;
            helpLabel.Text = "Add a sellable item to your Urban Silog catalog. All fields are kept in this session only.";
            // 
            // productNameLabel
            // 
            productNameLabel.Location = new Point(26, 108);
            productNameLabel.Name = "productNameLabel";
            productNameLabel.Size = new Size(132, 25);
            productNameLabel.TabIndex = 2;
            productNameLabel.Text = "Product / menu name";
            productNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // productNameTextBox
            // 
            productNameTextBox.Location = new Point(166, 108);
            productNameTextBox.MaxLength = 80;
            productNameTextBox.Name = "productNameTextBox";
            productNameTextBox.PlaceholderText = "e.g. Longsilog";
            productNameTextBox.Size = new Size(286, 23);
            productNameTextBox.TabIndex = 0;
            // 
            // descriptionLabel
            // 
            descriptionLabel.Location = new Point(26, 145);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(132, 25);
            descriptionLabel.TabIndex = 3;
            descriptionLabel.Text = "Description";
            descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.Location = new Point(166, 145);
            descriptionTextBox.MaxLength = 160;
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.PlaceholderText = "What's included in this item?";
            descriptionTextBox.Size = new Size(286, 23);
            descriptionTextBox.TabIndex = 1;
            // 
            // categoryLabel
            // 
            categoryLabel.Location = new Point(26, 182);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(132, 25);
            categoryLabel.TabIndex = 4;
            categoryLabel.Text = "Category";
            categoryLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // categoryComboBox
            // 
            categoryComboBox.FormattingEnabled = true;
            categoryComboBox.Items.AddRange(new object[] { "Meals", "Drinks", "Add-ons", "Desserts" });
            categoryComboBox.Location = new Point(166, 182);
            categoryComboBox.Name = "categoryComboBox";
            categoryComboBox.Size = new Size(286, 23);
            categoryComboBox.TabIndex = 2;
            // 
            // priceLabel
            // 
            priceLabel.Location = new Point(26, 219);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new Size(132, 25);
            priceLabel.TabIndex = 5;
            priceLabel.Text = "Selling price (₱)";
            priceLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // priceNumericUpDown
            // 
            priceNumericUpDown.DecimalPlaces = 2;
            priceNumericUpDown.Location = new Point(166, 219);
            priceNumericUpDown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            priceNumericUpDown.Name = "priceNumericUpDown";
            priceNumericUpDown.Size = new Size(286, 23);
            priceNumericUpDown.TabIndex = 3;
            priceNumericUpDown.ThousandsSeparator = true;
            priceNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // stockLabel
            // 
            stockLabel.Location = new Point(26, 256);
            stockLabel.Name = "stockLabel";
            stockLabel.Size = new Size(132, 25);
            stockLabel.TabIndex = 6;
            stockLabel.Text = "Starting stock";
            stockLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // stockNumericUpDown
            // 
            stockNumericUpDown.Location = new Point(166, 256);
            stockNumericUpDown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            stockNumericUpDown.Name = "stockNumericUpDown";
            stockNumericUpDown.Size = new Size(286, 23);
            stockNumericUpDown.TabIndex = 4;
            stockNumericUpDown.ThousandsSeparator = true;
            // 
            // reorderLabel
            // 
            reorderLabel.Location = new Point(26, 293);
            reorderLabel.Name = "reorderLabel";
            reorderLabel.Size = new Size(132, 25);
            reorderLabel.TabIndex = 7;
            reorderLabel.Text = "Low-stock alert at";
            reorderLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // reorderNumericUpDown
            // 
            reorderNumericUpDown.Location = new Point(166, 293);
            reorderNumericUpDown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            reorderNumericUpDown.Name = "reorderNumericUpDown";
            reorderNumericUpDown.Size = new Size(286, 23);
            reorderNumericUpDown.TabIndex = 5;
            reorderNumericUpDown.ThousandsSeparator = true;
            reorderNumericUpDown.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(31, 83, 106);
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(246, 342);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(100, 34);
            saveButton.TabIndex = 6;
            saveButton.Text = "Save item";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += saveButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(171, 183, 187);
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.Location = new Point(352, 342);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(100, 34);
            cancelButton.TabIndex = 7;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            // 
            // ProductEntryForm
            // 
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 239, 227);
            CancelButton = cancelButton;
            ClientSize = new Size(480, 400);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            Controls.Add(reorderNumericUpDown);
            Controls.Add(reorderLabel);
            Controls.Add(stockNumericUpDown);
            Controls.Add(stockLabel);
            Controls.Add(priceNumericUpDown);
            Controls.Add(priceLabel);
            Controls.Add(categoryComboBox);
            Controls.Add(categoryLabel);
            Controls.Add(descriptionTextBox);
            Controls.Add(descriptionLabel);
            Controls.Add(productNameTextBox);
            Controls.Add(productNameLabel);
            Controls.Add(helpLabel);
            Controls.Add(formHeaderPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProductEntryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Product Details";
            formHeaderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)priceNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)stockNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)reorderNumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
