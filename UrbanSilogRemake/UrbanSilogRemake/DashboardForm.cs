using System.ComponentModel;

namespace UrbanSilogRemake
{
    public partial class DashboardForm : Form
    {
        private readonly BindingList<InventoryProduct> _products = new()
        {
            new("Baconsilog", "2pc bacon, fried rice, egg", "Meals", 59m, 18, 5),
            new("Bangsilog", "1pc bangus, fried rice, egg", "Meals", 75m, 12, 5),
            new("Chicksilog", "1pc chicken, fried rice, egg", "Meals", 89m, 9, 5),
            new("Coke Mismo", "Coke Mismo", "Drinks", 20m, 24, 6),
            new("Egg", "Extra egg", "Add-ons", 12m, 30, 8),
            new("Eggpie", "Eggpie", "Desserts", 15m, 10, 3),
            new("Hotdogsilog", "2pc hotdog, fried rice, egg", "Meals", 69m, 14, 5),
            new("Lecheflan", "Lecheflan", "Desserts", 70m, 6, 2),
            new("Longsilog", "3pcs longganisa, fried rice, egg", "Meals", 69m, 11, 5),
            new("Mountain Dew", "Mountain Dew", "Drinks", 21m, 20, 6),
            new("Burgersilog", "2pc patty, fried rice, egg", "Meals", 69m, 8, 4),
            new("Rice", "Extra rice", "Add-ons", 15m, 35, 10),
            new("Royal", "300ml", "Drinks", 18m, 16, 5),
            new("Tapsilog", "Tapa, fried rice, egg", "Meals", 89m, 7, 5),
            new("Zesto Apple", "Zesto Apple", "Drinks", 18m, 22, 6)
        };
        private readonly BindingList<SupplierRecord> _suppliers = new()
        {
            new() { Company = "Golden Farm Supply", Contact = "M. Reyes", Phone = "0917 123 4567", Email = "orders@goldenfarm.example", Supplies = "Eggs, rice" },
            new() { Company = "North Star Meats", Contact = "A. Santos", Phone = "0918 234 5678", Email = "sales@northstar.example", Supplies = "Bacon, hotdog" },
            new() { Company = "Fresh Catch Trading", Contact = "J. Cruz", Phone = "0920 345 6789", Email = "hello@freshcatch.example", Supplies = "Bangus, tapa" },
            new() { Company = "Daily Drinks Depot", Contact = "L. Garcia", Phone = "0921 456 7890", Email = "team@drinksdepot.example", Supplies = "Bottled drinks" }
        };

        private int _defaultReorderLevel = 5;
        private string _storeName = "Urban Silog";
        private string _storeAddress = string.Empty;
        private string _contactNumber = string.Empty;
        private readonly StockPage _stockPage;
        private readonly SupplierPage _supplierPage;
        private readonly SettingsPage _settingsPage;

        public DashboardForm()
        {
            InitializeComponent();
            _stockPage = new StockPage(_products) { Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Visible = false };
            _supplierPage = new SupplierPage(_suppliers) { Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Visible = false };
            _settingsPage = new SettingsPage(_storeName, _storeAddress, _contactNumber, _defaultReorderLevel) { Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Visible = false };
            Controls.Add(_stockPage);
            Controls.Add(_supplierPage);
            Controls.Add(_settingsPage);
            _stockPage.StockChanged += (_, _) => RefreshProductList();
            _settingsPage.SettingsSaved += SettingsPage_SettingsSaved;
            dashboardTabButton.Click += dashboardTabButton_Click;
            inStockTabButton.Click += inStockTabButton_Click;
            supplierTabButton.Click += supplierTabButton_Click;
            settingsTabButton.Click += settingsTabButton_Click;
            recordTabButton.Click += recordTabButton_Click;
            logoutTabButton.Click += logoutTabButton_Click;
            navigationPanel.SizeChanged += (_, _) => ResizeNavigationTabs();
            SizeChanged += (_, _) => LayoutPagesBelowHeader();
            LayoutPagesBelowHeader();
            dashboardContentPanel.AutoScroll = true;
            dashboardCardsLayout.Dock = DockStyle.Top;
            dashboardCardsLayout.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dashboardContentPanel.SizeChanged += (_, _) => LayoutDashboardCards();
            dashboardCardsLayout.SizeChanged += (_, _) => LayoutDashboardCardContents();
            productToolbarPanel.SizeChanged += (_, _) => LayoutProductToolbar();
            ResizeNavigationTabs();
            LayoutDashboardCards();
            LayoutProductToolbar();
            RefreshProductList();
            ShowDashboard();
        }

        private void dashboardTabButton_Click(object? sender, EventArgs e) => ShowPage(dashboardContentPanel, dashboardTabButton, "Dashboard");

        private void productTabButton_Click(object? sender, EventArgs e) => ShowPage(productContentPanel, productTabButton, "Product List");

        private void inStockTabButton_Click(object? sender, EventArgs e) => ShowPage(_stockPage, inStockTabButton, "In Stock");

        private void supplierTabButton_Click(object? sender, EventArgs e) => ShowPage(_supplierPage, supplierTabButton, "Supplier");

        private void settingsTabButton_Click(object? sender, EventArgs e) => ShowPage(_settingsPage, settingsTabButton, "Settings");

        private void SettingsPage_SettingsSaved(object? sender, EventArgs e)
        {
            _storeName = _settingsPage.StoreName;
            _storeAddress = _settingsPage.StoreAddress;
            _contactNumber = _settingsPage.ContactNumber;
            _defaultReorderLevel = _settingsPage.DefaultReorderLevel;
            Text = $"{_storeName} Inventory";
        }

        private void recordTabButton_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, "The customer purchase record screen will be added later.", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void logoutTabButton_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ShowDashboard()
        {
            ShowPage(dashboardContentPanel, dashboardTabButton, "Dashboard");
        }

        private void LayoutPagesBelowHeader()
        {
            if (headerPanel is null || dashboardContentPanel is null)
                return;

            var pageBounds = new Rectangle(0, headerPanel.Bottom, ClientSize.Width, Math.Max(0, ClientSize.Height - headerPanel.Bottom));
            dashboardContentPanel.Bounds = pageBounds;
            productContentPanel.Bounds = pageBounds;
            _stockPage.Bounds = pageBounds;
            _supplierPage.Bounds = pageBounds;
            _settingsPage.Bounds = pageBounds;
            headerPanel.BringToFront();
        }

        private void ShowPage(Control selectedPage, Button selectedButton, string title)
        {
            dashboardContentPanel.Visible = false;
            productContentPanel.Visible = false;
            _stockPage.Visible = false;
            _supplierPage.Visible = false;
            _settingsPage.Visible = false;
            selectedPage.Visible = true;
            selectedPage.BringToFront();
            headerPanel.BringToFront();
            pageTitleLabel.Text = title;
            SetSelectedTab(selectedButton);
        }

        private void ResizeNavigationTabs()
        {
            var tabs = new[]
            {
                dashboardTabButton,
                productTabButton,
                inStockTabButton,
                supplierTabButton,
                recordTabButton,
                settingsTabButton,
                logoutTabButton
            };

            for (var index = 0; index < tabs.Length; index++)
            {
                var left = index * navigationPanel.ClientSize.Width / tabs.Length;
                var right = (index + 1) * navigationPanel.ClientSize.Width / tabs.Length;
                tabs[index].Bounds = new Rectangle(left, 0, right - left, navigationPanel.ClientSize.Height);
            }
        }

        private void LayoutDashboardCards()
        {
            if (dashboardContentPanel is null || dashboardCardsLayout is null)
                return;

            var availableWidth = Math.Max(0, dashboardContentPanel.ClientSize.Width - dashboardContentPanel.Padding.Horizontal - 24);
            var availableHeight = Math.Max(0, dashboardContentPanel.ClientSize.Height - dashboardContentPanel.Padding.Vertical - 24);
            var rowHeight = Math.Max(190, availableHeight / 2);

            dashboardCardsLayout.Width = availableWidth;
            dashboardCardsLayout.Height = rowHeight * 2;
            dashboardCardsLayout.Location = new Point(dashboardContentPanel.Padding.Left + 12, dashboardContentPanel.Padding.Top + 12);
            dashboardCardsLayout.ColumnStyles.Clear();
            dashboardCardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            dashboardCardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            dashboardCardsLayout.RowStyles.Clear();
            dashboardCardsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
            dashboardCardsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
            LayoutDashboardCardContents();
        }

        private void LayoutDashboardCardContents()
        {
            LayoutDashboardCard(dailySalesCard, dailySalesTitleLabel, dailySalesIconLabel, dailySalesValueLabel, dailySalesDescriptionLabel);
            LayoutDashboardCard(totalProductCard, totalProductTitleLabel, totalProductIconLabel, totalProductValueLabel, totalProductDescriptionLabel);
            LayoutDashboardCard(stockOnHandCard, stockOnHandTitleLabel, stockOnHandIconLabel, stockOnHandValueLabel, stockOnHandDescriptionLabel);
            LayoutDashboardCard(criticalItemsCard, criticalItemsTitleLabel, criticalItemsIconLabel, criticalItemsValueLabel, criticalItemsDescriptionLabel);
        }

        private static void LayoutDashboardCard(Panel card, Label title, Label icon, Label value, Label description)
        {
            if (card.Width <= 0 || card.Height <= 0)
                return;

            var padding = 14;
            var contentTop = 48;
            var iconWidth = Math.Min(96, Math.Max(64, (card.ClientSize.Width - padding * 3) / 3));
            var textLeft = padding + iconWidth + 12;
            var textWidth = Math.Max(80, card.ClientSize.Width - textLeft - padding);
            var contentHeight = Math.Max(45, card.ClientSize.Height - contentTop - padding);

            title.SetBounds(padding, 10, Math.Max(100, card.ClientSize.Width - padding * 2), 30);
            icon.SetBounds(padding, contentTop, iconWidth, contentHeight);
            value.SetBounds(textLeft, contentTop, textWidth, 38);
            description.SetBounds(textLeft, contentTop + 40, textWidth, Math.Max(35, contentHeight - 40));
        }

        private void LayoutProductToolbar()
        {
            if (productToolbarPanel is null || productSearchTextBox is null)
                return;

            var width = productToolbarPanel.ClientSize.Width;
            var filterWidth = 180;
            var availableSearchWidth = width - 20 - 20 - filterWidth - 12;
            var searchWidth = Math.Min(460, Math.Max(180, availableSearchWidth));

            productSearchTextBox.SetBounds(20, 75, searchWidth, 28);
            productCategoryComboBox.SetBounds(20 + searchWidth + 12, 75, filterWidth, 28);
            addMenuButton.Location = new Point(width - 20 - addMenuButton.Width, 13);
            addProductButton.Location = new Point(addMenuButton.Left - 12 - addProductButton.Width, 13);
            productSubtitleLabel.Width = Math.Max(180, addProductButton.Left - productSubtitleLabel.Left - 12);
        }

        private void SetSelectedTab(Button selectedButton)
        {
            foreach (Control control in navigationPanel.Controls)
            {
                if (control is Button button)
                {
                    button.BackColor = button == selectedButton
                        ? Color.FromArgb(40, 105, 132)
                        : Color.FromArgb(24, 70, 91);
                    button.Font = new Font("Segoe UI", 8F, button == selectedButton ? FontStyle.Bold : FontStyle.Regular);
                }
            }
        }

        private void addProductButton_Click(object? sender, EventArgs e)
        {
            AddOrEditProduct(null, "Add Product");
        }

        private void addMenuButton_Click(object? sender, EventArgs e)
        {
            AddOrEditProduct(null, "Add Menu Item");
        }

        private void AddOrEditProduct(InventoryProduct? product, string heading)
        {
            using var entryForm = new ProductEntryForm(heading);
            if (product is not null)
            {
                entryForm.SetValues(product.Name, product.Description, product.Category, product.Price, product.Stock, product.ReorderLevel);
            }
            else
            {
                entryForm.SetValues(string.Empty, string.Empty, "Meals", 1m, 0, _defaultReorderLevel);
            }

            if (entryForm.ShowDialog(this) != DialogResult.OK)
                return;

            if (product is null)
            {
                _products.Add(new InventoryProduct(
                    entryForm.ProductNameValue,
                    entryForm.DescriptionValue,
                    entryForm.CategoryValue,
                    entryForm.PriceValue,
                    entryForm.StockValue,
                    entryForm.ReorderLevelValue));
            }
            else
            {
                product.Name = entryForm.ProductNameValue;
                product.Description = entryForm.DescriptionValue;
                product.Category = entryForm.CategoryValue;
                product.Price = entryForm.PriceValue;
                product.Stock = entryForm.StockValue;
                product.ReorderLevel = entryForm.ReorderLevelValue;
            }

            RefreshProductList();
        }

        private void productSearchTextBox_TextChanged(object? sender, EventArgs e) => RefreshProductList();

        private void productCategoryComboBox_SelectedIndexChanged(object? sender, EventArgs e) => RefreshProductList();

        private void productGridView_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || productGridView.Rows[e.RowIndex].DataBoundItem is not InventoryProduct product)
                return;

            if (productGridView.Columns[e.ColumnIndex] == editProductColumn)
            {
                AddOrEditProduct(product, "Edit Product");
            }
            else if (productGridView.Columns[e.ColumnIndex] == deleteProductColumn)
            {
                var result = MessageBox.Show(this, $"Remove {product.Name} from this session's product list?", "Remove product", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    _products.Remove(product);
                    RefreshProductList();
                }
            }
        }

        private void RefreshProductList()
        {
            if (productGridView is null)
                return;

            var searchText = productSearchTextBox?.Text.Trim() ?? string.Empty;
            var selectedCategory = productCategoryComboBox?.SelectedItem?.ToString() ?? "All categories";
            var filteredProducts = _products
                .Where(product => (selectedCategory == "All categories" || product.Category == selectedCategory)
                    && (searchText.Length == 0
                        || product.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase)
                        || product.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase)
                        || product.Category.Contains(searchText, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            productGridView.DataSource = filteredProducts;
            productCountLabel.Text = $"Showing {filteredProducts.Count} of {_products.Count} items  •  Session-only preview";
            totalProductValueLabel.Text = _products.Count.ToString();
            stockOnHandValueLabel.Text = _products.Sum(product => product.Stock).ToString("N0");
            criticalItemsValueLabel.Text = $"{_products.Count(product => product.Stock <= product.ReorderLevel)} items";
        }
    }
}
