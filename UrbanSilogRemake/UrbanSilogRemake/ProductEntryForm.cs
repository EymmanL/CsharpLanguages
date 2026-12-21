namespace UrbanSilogRemake
{
    public partial class ProductEntryForm : Form
    {
        public ProductEntryForm(string heading)
        {
            InitializeComponent();
            Text = heading;
            formHeadingLabel.Text = heading;
        }

        public string ProductNameValue => productNameTextBox.Text.Trim();
        public string DescriptionValue => descriptionTextBox.Text.Trim();
        public string CategoryValue => categoryComboBox.Text.Trim();
        public decimal PriceValue => priceNumericUpDown.Value;
        public int StockValue => (int)stockNumericUpDown.Value;
        public int ReorderLevelValue => (int)reorderNumericUpDown.Value;

        public void SetValues(string name, string description, string category, decimal price, int stock, int reorderLevel)
        {
            productNameTextBox.Text = name;
            descriptionTextBox.Text = description;
            categoryComboBox.Text = category;
            priceNumericUpDown.Value = Math.Clamp(price, priceNumericUpDown.Minimum, priceNumericUpDown.Maximum);
            stockNumericUpDown.Value = Math.Clamp(stock, (int)stockNumericUpDown.Minimum, (int)stockNumericUpDown.Maximum);
            reorderNumericUpDown.Value = Math.Clamp(reorderLevel, (int)reorderNumericUpDown.Minimum, (int)reorderNumericUpDown.Maximum);
        }

        private void saveButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ProductNameValue))
            {
                MessageBox.Show(this, "Enter a product or menu item name.", "Product name required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                productNameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(CategoryValue))
            {
                MessageBox.Show(this, "Choose or enter a category.", "Category required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                categoryComboBox.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
