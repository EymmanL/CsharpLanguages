using System.ComponentModel;

namespace UrbanSilogRemake
{
    public partial class StockPage : UserControl
    {
        private readonly BindingList<InventoryProduct> _products;

        public event EventHandler? StockChanged;

        public StockPage(BindingList<InventoryProduct> products)
        {
            _products = products;
            InitializeComponent();
            stockGridView.DataSource = _products;
            RefreshStockView();
        }

        private void searchTextBox_TextChanged(object? sender, EventArgs e) => RefreshStockView();

        private void stockGridView_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            RefreshStockView();
            StockChanged?.Invoke(this, EventArgs.Empty);
        }

        private void stockGridView_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show(this, "Enter a whole number of zero or greater for stock.", "Invalid stock quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void RefreshStockView()
        {
            var search = searchTextBox.Text.Trim();
            foreach (DataGridViewRow row in stockGridView.Rows)
            {
                if (row.DataBoundItem is not InventoryProduct product)
                    continue;

                row.Visible = search.Length == 0
                    || product.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || product.Category.Contains(search, StringComparison.OrdinalIgnoreCase);
                row.Cells[statusColumn.Index].Value = product.StockStatus;
            }

            var visibleProducts = _products.Count(product => search.Length == 0
                || product.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || product.Category.Contains(search, StringComparison.OrdinalIgnoreCase));
            var lowStockCount = _products.Count(product => product.Stock <= product.ReorderLevel);
            summaryLabel.Text = $"{visibleProducts} products shown  •  {lowStockCount} low-stock alerts  •  Edit the quantity cell to update stock";
        }
    }
}
