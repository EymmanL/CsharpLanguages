namespace UrbanSilogRemake
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel headerPanel = null!;
        private Panel profilePanel = null!;
        private Label profileIconLabel = null!;
        private Label profileNameLabel = null!;
        private Label profileRoleLabel = null!;
        private Label pageTitleLabel = null!;
        private Panel navigationPanel = null!;
        private Button dashboardTabButton = null!;
        private Button productTabButton = null!;
        private Button inStockTabButton = null!;
        private Button supplierTabButton = null!;
        private Button recordTabButton = null!;
        private Button settingsTabButton = null!;
        private Button logoutTabButton = null!;
        private Panel dashboardContentPanel = null!;
        private TableLayoutPanel dashboardCardsLayout = null!;
        private Panel dailySalesCard = null!;
        private Label dailySalesTitleLabel = null!;
        private Label dailySalesIconLabel = null!;
        private Label dailySalesValueLabel = null!;
        private Label dailySalesDescriptionLabel = null!;
        private Panel totalProductCard = null!;
        private Label totalProductTitleLabel = null!;
        private Label totalProductIconLabel = null!;
        private Label totalProductValueLabel = null!;
        private Label totalProductDescriptionLabel = null!;
        private Panel stockOnHandCard = null!;
        private Label stockOnHandTitleLabel = null!;
        private Label stockOnHandIconLabel = null!;
        private Label stockOnHandValueLabel = null!;
        private Label stockOnHandDescriptionLabel = null!;
        private Panel criticalItemsCard = null!;
        private Label criticalItemsTitleLabel = null!;
        private Label criticalItemsIconLabel = null!;
        private Label criticalItemsValueLabel = null!;
        private Label criticalItemsDescriptionLabel = null!;
        private Panel productContentPanel = null!;
        private Panel productToolbarPanel = null!;
        private Label productPageTitleLabel = null!;
        private Label productSubtitleLabel = null!;
        private TextBox productSearchTextBox = null!;
        private ComboBox productCategoryComboBox = null!;
        private Button addProductButton = null!;
        private Button addMenuButton = null!;
        private DataGridView productGridView = null!;
        private DataGridViewTextBoxColumn productNameColumn = null!;
        private DataGridViewTextBoxColumn productDescriptionColumn = null!;
        private DataGridViewTextBoxColumn productCategoryColumn = null!;
        private DataGridViewTextBoxColumn productPriceColumn = null!;
        private DataGridViewTextBoxColumn productStockColumn = null!;
        private DataGridViewButtonColumn editProductColumn = null!;
        private DataGridViewButtonColumn deleteProductColumn = null!;
        private Panel productFooterPanel = null!;
        private Label productCountLabel = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            headerPanel = new Panel();
            profilePanel = new Panel();
            profileIconLabel = new Label();
            profileNameLabel = new Label();
            profileRoleLabel = new Label();
            pageTitleLabel = new Label();
            navigationPanel = new Panel();
            dashboardTabButton = new Button();
            productTabButton = new Button();
            inStockTabButton = new Button();
            supplierTabButton = new Button();
            recordTabButton = new Button();
            settingsTabButton = new Button();
            logoutTabButton = new Button();
            dashboardContentPanel = new Panel();
            dashboardCardsLayout = new TableLayoutPanel();
            dailySalesCard = new Panel();
            dailySalesTitleLabel = new Label();
            dailySalesIconLabel = new Label();
            dailySalesValueLabel = new Label();
            dailySalesDescriptionLabel = new Label();
            totalProductCard = new Panel();
            totalProductTitleLabel = new Label();
            totalProductIconLabel = new Label();
            totalProductValueLabel = new Label();
            totalProductDescriptionLabel = new Label();
            stockOnHandCard = new Panel();
            stockOnHandTitleLabel = new Label();
            stockOnHandIconLabel = new Label();
            stockOnHandValueLabel = new Label();
            stockOnHandDescriptionLabel = new Label();
            criticalItemsCard = new Panel();
            criticalItemsTitleLabel = new Label();
            criticalItemsIconLabel = new Label();
            criticalItemsValueLabel = new Label();
            criticalItemsDescriptionLabel = new Label();
            productContentPanel = new Panel();
            productGridView = new DataGridView();
            editProductColumn = new DataGridViewButtonColumn();
            deleteProductColumn = new DataGridViewButtonColumn();
            productFooterPanel = new Panel();
            productCountLabel = new Label();
            productToolbarPanel = new Panel();
            productPageTitleLabel = new Label();
            productSubtitleLabel = new Label();
            addProductButton = new Button();
            addMenuButton = new Button();
            productSearchTextBox = new TextBox();
            productCategoryComboBox = new ComboBox();
            headerPanel.SuspendLayout();
            profilePanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            dashboardContentPanel.SuspendLayout();
            dashboardCardsLayout.SuspendLayout();
            dailySalesCard.SuspendLayout();
            totalProductCard.SuspendLayout();
            stockOnHandCard.SuspendLayout();
            criticalItemsCard.SuspendLayout();
            productContentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)productGridView).BeginInit();
            productFooterPanel.SuspendLayout();
            productToolbarPanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(31, 83, 106);
            headerPanel.Controls.Add(profilePanel);
            headerPanel.Controls.Add(pageTitleLabel);
            headerPanel.Controls.Add(navigationPanel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1040, 82);
            headerPanel.TabIndex = 0;
            // 
            // profilePanel
            // 
            profilePanel.BackColor = Color.FromArgb(24, 70, 91);
            profilePanel.Controls.Add(profileIconLabel);
            profilePanel.Controls.Add(profileNameLabel);
            profilePanel.Controls.Add(profileRoleLabel);
            profilePanel.Location = new Point(0, 0);
            profilePanel.Name = "profilePanel";
            profilePanel.Size = new Size(96, 82);
            profilePanel.TabIndex = 0;
            // 
            // profileIconLabel
            // 
            profileIconLabel.BorderStyle = BorderStyle.FixedSingle;
            profileIconLabel.Font = new Font("Segoe UI", 23F);
            profileIconLabel.ForeColor = Color.WhiteSmoke;
            profileIconLabel.Location = new Point(32, 3);
            profileIconLabel.Name = "profileIconLabel";
            profileIconLabel.Size = new Size(32, 37);
            profileIconLabel.TabIndex = 0;
            profileIconLabel.Text = "U";
            profileIconLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // profileNameLabel
            // 
            profileNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            profileNameLabel.ForeColor = Color.White;
            profileNameLabel.Location = new Point(4, 41);
            profileNameLabel.Name = "profileNameLabel";
            profileNameLabel.Size = new Size(88, 18);
            profileNameLabel.TabIndex = 1;
            profileNameLabel.Text = "Emman";
            profileNameLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // profileRoleLabel
            // 
            profileRoleLabel.Font = new Font("Segoe UI", 8F);
            profileRoleLabel.ForeColor = Color.FromArgb(197, 216, 222);
            profileRoleLabel.Location = new Point(4, 58);
            profileRoleLabel.Name = "profileRoleLabel";
            profileRoleLabel.Size = new Size(88, 18);
            profileRoleLabel.TabIndex = 2;
            profileRoleLabel.Text = "Administrator";
            profileRoleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pageTitleLabel
            // 
            pageTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageTitleLabel.Font = new Font("Georgia", 16F, FontStyle.Bold);
            pageTitleLabel.ForeColor = Color.White;
            pageTitleLabel.Location = new Point(96, 0);
            pageTitleLabel.Name = "pageTitleLabel";
            pageTitleLabel.Size = new Size(944, 40);
            pageTitleLabel.TabIndex = 1;
            pageTitleLabel.Text = "Dashboard";
            pageTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // navigationPanel
            // 
            navigationPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            navigationPanel.BackColor = Color.FromArgb(24, 70, 91);
            navigationPanel.Controls.Add(dashboardTabButton);
            navigationPanel.Controls.Add(productTabButton);
            navigationPanel.Controls.Add(inStockTabButton);
            navigationPanel.Controls.Add(supplierTabButton);
            navigationPanel.Controls.Add(recordTabButton);
            navigationPanel.Controls.Add(settingsTabButton);
            navigationPanel.Controls.Add(logoutTabButton);
            navigationPanel.Location = new Point(96, 40);
            navigationPanel.Name = "navigationPanel";
            navigationPanel.Size = new Size(944, 42);
            navigationPanel.TabIndex = 2;
            // 
            // dashboardTabButton
            // 
            dashboardTabButton.BackColor = Color.FromArgb(40, 105, 132);
            dashboardTabButton.FlatAppearance.BorderColor = Color.FromArgb(15, 47, 63);
            dashboardTabButton.FlatStyle = FlatStyle.Flat;
            dashboardTabButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dashboardTabButton.ForeColor = Color.White;
            dashboardTabButton.Location = new Point(0, 0);
            dashboardTabButton.Name = "dashboardTabButton";
            dashboardTabButton.Size = new Size(89, 42);
            dashboardTabButton.TabIndex = 0;
            dashboardTabButton.Text = "Dashboard";
            dashboardTabButton.UseVisualStyleBackColor = false;
            // 
            // productTabButton
            // 
            productTabButton.BackColor = Color.FromArgb(31, 83, 106);
            productTabButton.FlatAppearance.BorderColor = Color.FromArgb(15, 47, 63);
            productTabButton.FlatStyle = FlatStyle.Flat;
            productTabButton.Font = new Font("Segoe UI", 8F);
            productTabButton.ForeColor = Color.White;
            productTabButton.Location = new Point(89, 0);
            productTabButton.Name = "productTabButton";
            productTabButton.Size = new Size(88, 42);
            productTabButton.TabIndex = 1;
            productTabButton.Text = "Product";
            productTabButton.UseVisualStyleBackColor = false;
            productTabButton.Click += productTabButton_Click;
            // 
            // inStockTabButton
            // 
            inStockTabButton.BackColor = Color.FromArgb(31, 83, 106);
            inStockTabButton.FlatAppearance.BorderColor = Color.FromArgb(15, 47, 63);
            inStockTabButton.FlatStyle = FlatStyle.Flat;
            inStockTabButton.Font = new Font("Segoe UI", 8F);
            inStockTabButton.ForeColor = Color.White;
            inStockTabButton.Location = new Point(177, 0);
            inStockTabButton.Name = "inStockTabButton";
            inStockTabButton.Size = new Size(88, 42);
            inStockTabButton.TabIndex = 2;
            inStockTabButton.Text = "In Stock";
            inStockTabButton.UseVisualStyleBackColor = false;
            // 
            // supplierTabButton
            // 
            supplierTabButton.BackColor = Color.FromArgb(31, 83, 106);
            supplierTabButton.FlatAppearance.BorderColor = Color.FromArgb(15, 47, 63);
            supplierTabButton.FlatStyle = FlatStyle.Flat;
            supplierTabButton.Font = new Font("Segoe UI", 8F);
            supplierTabButton.ForeColor = Color.White;
            supplierTabButton.Location = new Point(265, 0);
            supplierTabButton.Name = "supplierTabButton";
            supplierTabButton.Size = new Size(88, 42);
            supplierTabButton.TabIndex = 3;
            supplierTabButton.Text = "Supplier";
            supplierTabButton.UseVisualStyleBackColor = false;
            // 
            // recordTabButton
            // 
            recordTabButton.BackColor = Color.FromArgb(31, 83, 106);
            recordTabButton.FlatAppearance.BorderColor = Color.FromArgb(15, 47, 63);
            recordTabButton.FlatStyle = FlatStyle.Flat;
            recordTabButton.Font = new Font("Segoe UI", 8F);
            recordTabButton.ForeColor = Color.White;
            recordTabButton.Location = new Point(353, 0);
            recordTabButton.Name = "recordTabButton";
            recordTabButton.Size = new Size(88, 42);
            recordTabButton.TabIndex = 4;
            recordTabButton.Text = "Record";
            recordTabButton.UseVisualStyleBackColor = false;
            // 
            // settingsTabButton
            // 
            settingsTabButton.BackColor = Color.FromArgb(31, 83, 106);
            settingsTabButton.FlatAppearance.BorderColor = Color.FromArgb(15, 47, 63);
            settingsTabButton.FlatStyle = FlatStyle.Flat;
            settingsTabButton.Font = new Font("Segoe UI", 8F);
            settingsTabButton.ForeColor = Color.White;
            settingsTabButton.Location = new Point(441, 0);
            settingsTabButton.Name = "settingsTabButton";
            settingsTabButton.Size = new Size(88, 42);
            settingsTabButton.TabIndex = 5;
            settingsTabButton.Text = "Settings";
            settingsTabButton.UseVisualStyleBackColor = false;
            // 
            // logoutTabButton
            // 
            logoutTabButton.BackColor = Color.FromArgb(31, 83, 106);
            logoutTabButton.FlatAppearance.BorderColor = Color.FromArgb(15, 47, 63);
            logoutTabButton.FlatStyle = FlatStyle.Flat;
            logoutTabButton.Font = new Font("Segoe UI", 8F);
            logoutTabButton.ForeColor = Color.White;
            logoutTabButton.Location = new Point(529, 0);
            logoutTabButton.Name = "logoutTabButton";
            logoutTabButton.Size = new Size(95, 42);
            logoutTabButton.TabIndex = 6;
            logoutTabButton.Text = "Logout";
            logoutTabButton.UseVisualStyleBackColor = false;
            // 
            // dashboardContentPanel
            // 
            dashboardContentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dashboardContentPanel.BackColor = Color.FromArgb(207, 220, 224);
            dashboardContentPanel.Controls.Add(dashboardCardsLayout);
            dashboardContentPanel.Location = new Point(0, 82);
            dashboardContentPanel.Name = "dashboardContentPanel";
            dashboardContentPanel.Padding = new Padding(12);
            dashboardContentPanel.Size = new Size(1040, 618);
            dashboardContentPanel.TabIndex = 1;
            // 
            // dashboardCardsLayout
            // 
            dashboardCardsLayout.ColumnCount = 2;
            dashboardCardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            dashboardCardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            dashboardCardsLayout.Controls.Add(dailySalesCard, 0, 0);
            dashboardCardsLayout.Controls.Add(totalProductCard, 1, 0);
            dashboardCardsLayout.Controls.Add(stockOnHandCard, 0, 1);
            dashboardCardsLayout.Controls.Add(criticalItemsCard, 1, 1);
            dashboardCardsLayout.Dock = DockStyle.Fill;
            dashboardCardsLayout.Location = new Point(12, 12);
            dashboardCardsLayout.Name = "dashboardCardsLayout";
            dashboardCardsLayout.Padding = new Padding(8);
            dashboardCardsLayout.RowCount = 2;
            dashboardCardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            dashboardCardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            dashboardCardsLayout.Size = new Size(1016, 594);
            dashboardCardsLayout.TabIndex = 0;
            // 
            // dailySalesCard
            // 
            dailySalesCard.BackColor = Color.FromArgb(0, 173, 105);
            dailySalesCard.Controls.Add(dailySalesTitleLabel);
            dailySalesCard.Controls.Add(dailySalesIconLabel);
            dailySalesCard.Controls.Add(dailySalesValueLabel);
            dailySalesCard.Controls.Add(dailySalesDescriptionLabel);
            dailySalesCard.Dock = DockStyle.Fill;
            dailySalesCard.Location = new Point(18, 18);
            dailySalesCard.Margin = new Padding(10);
            dailySalesCard.Name = "dailySalesCard";
            dailySalesCard.Size = new Size(480, 269);
            dailySalesCard.TabIndex = 0;
            // 
            // dailySalesTitleLabel
            // 
            dailySalesTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dailySalesTitleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            dailySalesTitleLabel.ForeColor = Color.White;
            dailySalesTitleLabel.Location = new Point(12, 8);
            dailySalesTitleLabel.Name = "dailySalesTitleLabel";
            dailySalesTitleLabel.Size = new Size(540, 28);
            dailySalesTitleLabel.TabIndex = 0;
            dailySalesTitleLabel.Text = "Daily Sales";
            // 
            // dailySalesIconLabel
            // 
            dailySalesIconLabel.Font = new Font("Segoe UI Symbol", 42F, FontStyle.Bold);
            dailySalesIconLabel.ForeColor = Color.FromArgb(14, 45, 37);
            dailySalesIconLabel.Location = new Point(12, 39);
            dailySalesIconLabel.Name = "dailySalesIconLabel";
            dailySalesIconLabel.Size = new Size(95, 83);
            dailySalesIconLabel.TabIndex = 1;
            dailySalesIconLabel.Text = "$";
            dailySalesIconLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dailySalesValueLabel
            // 
            dailySalesValueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dailySalesValueLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            dailySalesValueLabel.ForeColor = Color.White;
            dailySalesValueLabel.Location = new Point(437, 41);
            dailySalesValueLabel.Name = "dailySalesValueLabel";
            dailySalesValueLabel.Size = new Size(118, 34);
            dailySalesValueLabel.TabIndex = 2;
            dailySalesValueLabel.Text = "P 168";
            dailySalesValueLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dailySalesDescriptionLabel
            // 
            dailySalesDescriptionLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dailySalesDescriptionLabel.Font = new Font("Segoe UI", 9F);
            dailySalesDescriptionLabel.ForeColor = Color.FromArgb(224, 255, 242);
            dailySalesDescriptionLabel.Location = new Point(116, 77);
            dailySalesDescriptionLabel.Name = "dailySalesDescriptionLabel";
            dailySalesDescriptionLabel.Size = new Size(439, 50);
            dailySalesDescriptionLabel.TabIndex = 3;
            dailySalesDescriptionLabel.Text = "Total sales recorded\nin the inventory";
            dailySalesDescriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // totalProductCard
            // 
            totalProductCard.BackColor = Color.FromArgb(194, 177, 0);
            totalProductCard.Controls.Add(totalProductTitleLabel);
            totalProductCard.Controls.Add(totalProductIconLabel);
            totalProductCard.Controls.Add(totalProductValueLabel);
            totalProductCard.Controls.Add(totalProductDescriptionLabel);
            totalProductCard.Dock = DockStyle.Fill;
            totalProductCard.Location = new Point(518, 18);
            totalProductCard.Margin = new Padding(10);
            totalProductCard.Name = "totalProductCard";
            totalProductCard.Size = new Size(480, 269);
            totalProductCard.TabIndex = 1;
            // 
            // totalProductTitleLabel
            // 
            totalProductTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            totalProductTitleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            totalProductTitleLabel.ForeColor = Color.White;
            totalProductTitleLabel.Location = new Point(12, 8);
            totalProductTitleLabel.Name = "totalProductTitleLabel";
            totalProductTitleLabel.Size = new Size(540, 28);
            totalProductTitleLabel.TabIndex = 0;
            totalProductTitleLabel.Text = "Total Product";
            // 
            // totalProductIconLabel
            // 
            totalProductIconLabel.Font = new Font("Segoe UI Symbol", 40F, FontStyle.Bold);
            totalProductIconLabel.ForeColor = Color.FromArgb(48, 44, 12);
            totalProductIconLabel.Location = new Point(12, 39);
            totalProductIconLabel.Name = "totalProductIconLabel";
            totalProductIconLabel.Size = new Size(95, 83);
            totalProductIconLabel.TabIndex = 1;
            totalProductIconLabel.Text = "▤";
            totalProductIconLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // totalProductValueLabel
            // 
            totalProductValueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            totalProductValueLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            totalProductValueLabel.ForeColor = Color.White;
            totalProductValueLabel.Location = new Point(437, 41);
            totalProductValueLabel.Name = "totalProductValueLabel";
            totalProductValueLabel.Size = new Size(118, 34);
            totalProductValueLabel.TabIndex = 2;
            totalProductValueLabel.Text = "17";
            totalProductValueLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // totalProductDescriptionLabel
            // 
            totalProductDescriptionLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            totalProductDescriptionLabel.Font = new Font("Segoe UI", 9F);
            totalProductDescriptionLabel.ForeColor = Color.FromArgb(255, 251, 217);
            totalProductDescriptionLabel.Location = new Point(116, 77);
            totalProductDescriptionLabel.Name = "totalProductDescriptionLabel";
            totalProductDescriptionLabel.Size = new Size(439, 50);
            totalProductDescriptionLabel.TabIndex = 3;
            totalProductDescriptionLabel.Text = "Total products recorded\nin the inventory";
            totalProductDescriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // stockOnHandCard
            // 
            stockOnHandCard.BackColor = Color.FromArgb(0, 112, 221);
            stockOnHandCard.Controls.Add(stockOnHandTitleLabel);
            stockOnHandCard.Controls.Add(stockOnHandIconLabel);
            stockOnHandCard.Controls.Add(stockOnHandValueLabel);
            stockOnHandCard.Controls.Add(stockOnHandDescriptionLabel);
            stockOnHandCard.Dock = DockStyle.Fill;
            stockOnHandCard.Location = new Point(18, 307);
            stockOnHandCard.Margin = new Padding(10);
            stockOnHandCard.Name = "stockOnHandCard";
            stockOnHandCard.Size = new Size(480, 269);
            stockOnHandCard.TabIndex = 2;
            // 
            // stockOnHandTitleLabel
            // 
            stockOnHandTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            stockOnHandTitleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            stockOnHandTitleLabel.ForeColor = Color.White;
            stockOnHandTitleLabel.Location = new Point(12, 8);
            stockOnHandTitleLabel.Name = "stockOnHandTitleLabel";
            stockOnHandTitleLabel.Size = new Size(540, 28);
            stockOnHandTitleLabel.TabIndex = 0;
            stockOnHandTitleLabel.Text = "Stock On Hand";
            // 
            // stockOnHandIconLabel
            // 
            stockOnHandIconLabel.Font = new Font("Segoe UI Symbol", 44F, FontStyle.Bold);
            stockOnHandIconLabel.ForeColor = Color.FromArgb(13, 39, 67);
            stockOnHandIconLabel.Location = new Point(12, 39);
            stockOnHandIconLabel.Name = "stockOnHandIconLabel";
            stockOnHandIconLabel.Size = new Size(95, 83);
            stockOnHandIconLabel.TabIndex = 1;
            stockOnHandIconLabel.Text = "↗";
            stockOnHandIconLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // stockOnHandValueLabel
            // 
            stockOnHandValueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            stockOnHandValueLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            stockOnHandValueLabel.ForeColor = Color.White;
            stockOnHandValueLabel.Location = new Point(437, 41);
            stockOnHandValueLabel.Name = "stockOnHandValueLabel";
            stockOnHandValueLabel.Size = new Size(118, 34);
            stockOnHandValueLabel.TabIndex = 2;
            stockOnHandValueLabel.Text = "1,64";
            stockOnHandValueLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stockOnHandDescriptionLabel
            // 
            stockOnHandDescriptionLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            stockOnHandDescriptionLabel.Font = new Font("Segoe UI", 9F);
            stockOnHandDescriptionLabel.ForeColor = Color.FromArgb(225, 242, 255);
            stockOnHandDescriptionLabel.Location = new Point(116, 77);
            stockOnHandDescriptionLabel.Name = "stockOnHandDescriptionLabel";
            stockOnHandDescriptionLabel.Size = new Size(439, 50);
            stockOnHandDescriptionLabel.TabIndex = 3;
            stockOnHandDescriptionLabel.Text = "Total product stock\ncurrently on hand";
            stockOnHandDescriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // criticalItemsCard
            // 
            criticalItemsCard.BackColor = Color.FromArgb(190, 48, 34);
            criticalItemsCard.Controls.Add(criticalItemsTitleLabel);
            criticalItemsCard.Controls.Add(criticalItemsIconLabel);
            criticalItemsCard.Controls.Add(criticalItemsValueLabel);
            criticalItemsCard.Controls.Add(criticalItemsDescriptionLabel);
            criticalItemsCard.Dock = DockStyle.Fill;
            criticalItemsCard.Location = new Point(518, 307);
            criticalItemsCard.Margin = new Padding(10);
            criticalItemsCard.Name = "criticalItemsCard";
            criticalItemsCard.Size = new Size(480, 269);
            criticalItemsCard.TabIndex = 3;
            // 
            // criticalItemsTitleLabel
            // 
            criticalItemsTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            criticalItemsTitleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            criticalItemsTitleLabel.ForeColor = Color.White;
            criticalItemsTitleLabel.Location = new Point(12, 8);
            criticalItemsTitleLabel.Name = "criticalItemsTitleLabel";
            criticalItemsTitleLabel.Size = new Size(540, 28);
            criticalItemsTitleLabel.TabIndex = 0;
            criticalItemsTitleLabel.Text = "Critical Items";
            // 
            // criticalItemsIconLabel
            // 
            criticalItemsIconLabel.Font = new Font("Segoe UI Symbol", 48F, FontStyle.Bold);
            criticalItemsIconLabel.ForeColor = Color.FromArgb(53, 18, 14);
            criticalItemsIconLabel.Location = new Point(12, 37);
            criticalItemsIconLabel.Name = "criticalItemsIconLabel";
            criticalItemsIconLabel.Size = new Size(95, 87);
            criticalItemsIconLabel.TabIndex = 1;
            criticalItemsIconLabel.Text = "!";
            criticalItemsIconLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // criticalItemsValueLabel
            // 
            criticalItemsValueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            criticalItemsValueLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            criticalItemsValueLabel.ForeColor = Color.White;
            criticalItemsValueLabel.Location = new Point(437, 41);
            criticalItemsValueLabel.Name = "criticalItemsValueLabel";
            criticalItemsValueLabel.Size = new Size(118, 34);
            criticalItemsValueLabel.TabIndex = 2;
            criticalItemsValueLabel.Text = "3 items";
            criticalItemsValueLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // criticalItemsDescriptionLabel
            // 
            criticalItemsDescriptionLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            criticalItemsDescriptionLabel.Font = new Font("Segoe UI", 9F);
            criticalItemsDescriptionLabel.ForeColor = Color.FromArgb(255, 229, 224);
            criticalItemsDescriptionLabel.Location = new Point(116, 77);
            criticalItemsDescriptionLabel.Name = "criticalItemsDescriptionLabel";
            criticalItemsDescriptionLabel.Size = new Size(439, 50);
            criticalItemsDescriptionLabel.TabIndex = 3;
            criticalItemsDescriptionLabel.Text = "Products running low\nin the inventory";
            criticalItemsDescriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // productContentPanel
            // 
            productContentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            productContentPanel.BackColor = Color.FromArgb(230, 237, 239);
            productContentPanel.Controls.Add(productGridView);
            productContentPanel.Controls.Add(productFooterPanel);
            productContentPanel.Controls.Add(productToolbarPanel);
            productContentPanel.Location = new Point(0, 82);
            productContentPanel.Name = "productContentPanel";
            productContentPanel.Size = new Size(1040, 618);
            productContentPanel.TabIndex = 2;
            productContentPanel.Visible = false;
            // 
            // productGridView
            // 
            productGridView.AllowUserToAddRows = false;
            productGridView.AllowUserToDeleteRows = false;
            productGridView.AllowUserToResizeRows = false;
            productGridView.BackgroundColor = Color.White;
            productGridView.BorderStyle = BorderStyle.None;
            productGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            productGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(31, 83, 106);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            productGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            productGridView.ColumnHeadersHeight = 36;
            productGridView.Columns.AddRange(new DataGridViewColumn[] { editProductColumn, deleteProductColumn });
            productGridView.Dock = DockStyle.Fill;
            productGridView.EnableHeadersVisualStyles = false;
            productGridView.GridColor = Color.FromArgb(216, 226, 229);
            productGridView.Location = new Point(0, 118);
            productGridView.MultiSelect = false;
            productGridView.Name = "productGridView";
            productGridView.ReadOnly = true;
            productGridView.RowHeadersVisible = false;
            productGridView.RowTemplate.Height = 31;
            productGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            productGridView.Size = new Size(1040, 470);
            productGridView.TabIndex = 1;
            productGridView.CellContentClick += productGridView_CellContentClick;
            // 
            // editProductColumn
            // 
            editProductColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            editProductColumn.HeaderText = "";
            editProductColumn.MinimumWidth = 54;
            editProductColumn.Name = "editProductColumn";
            editProductColumn.ReadOnly = true;
            editProductColumn.Text = "Edit";
            editProductColumn.UseColumnTextForButtonValue = true;
            editProductColumn.Width = 54;
            // 
            // deleteProductColumn
            // 
            deleteProductColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            deleteProductColumn.HeaderText = "";
            deleteProductColumn.MinimumWidth = 68;
            deleteProductColumn.Name = "deleteProductColumn";
            deleteProductColumn.ReadOnly = true;
            deleteProductColumn.Text = "Remove";
            deleteProductColumn.UseColumnTextForButtonValue = true;
            deleteProductColumn.Width = 68;
            // 
            // productFooterPanel
            // 
            productFooterPanel.BackColor = Color.FromArgb(24, 70, 91);
            productFooterPanel.Controls.Add(productCountLabel);
            productFooterPanel.Dock = DockStyle.Bottom;
            productFooterPanel.Location = new Point(0, 588);
            productFooterPanel.Name = "productFooterPanel";
            productFooterPanel.Size = new Size(1040, 30);
            productFooterPanel.TabIndex = 2;
            // 
            // productCountLabel
            // 
            productCountLabel.Dock = DockStyle.Fill;
            productCountLabel.Font = new Font("Segoe UI", 8F);
            productCountLabel.ForeColor = Color.White;
            productCountLabel.Location = new Point(0, 0);
            productCountLabel.Name = "productCountLabel";
            productCountLabel.Padding = new Padding(12, 0, 0, 0);
            productCountLabel.Size = new Size(1040, 30);
            productCountLabel.TabIndex = 0;
            productCountLabel.Text = "0 items";
            productCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // productToolbarPanel
            // 
            productToolbarPanel.BackColor = Color.FromArgb(230, 237, 239);
            productToolbarPanel.Controls.Add(productPageTitleLabel);
            productToolbarPanel.Controls.Add(productSubtitleLabel);
            productToolbarPanel.Controls.Add(addProductButton);
            productToolbarPanel.Controls.Add(addMenuButton);
            productToolbarPanel.Controls.Add(productSearchTextBox);
            productToolbarPanel.Controls.Add(productCategoryComboBox);
            productToolbarPanel.Dock = DockStyle.Top;
            productToolbarPanel.Location = new Point(0, 0);
            productToolbarPanel.Name = "productToolbarPanel";
            productToolbarPanel.Size = new Size(1040, 118);
            productToolbarPanel.TabIndex = 0;
            // 
            // productPageTitleLabel
            // 
            productPageTitleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            productPageTitleLabel.ForeColor = Color.FromArgb(31, 83, 106);
            productPageTitleLabel.Location = new Point(20, 9);
            productPageTitleLabel.Name = "productPageTitleLabel";
            productPageTitleLabel.Size = new Size(250, 28);
            productPageTitleLabel.TabIndex = 0;
            productPageTitleLabel.Text = "Product catalog";
            // 
            // productSubtitleLabel
            // 
            productSubtitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            productSubtitleLabel.Font = new Font("Segoe UI", 8F);
            productSubtitleLabel.ForeColor = Color.FromArgb(87, 105, 112);
            productSubtitleLabel.Location = new Point(21, 37);
            productSubtitleLabel.Name = "productSubtitleLabel";
            productSubtitleLabel.Size = new Size(690, 20);
            productSubtitleLabel.TabIndex = 1;
            productSubtitleLabel.Text = "Manage the dishes, drinks, and add-ons offered by Urban Silog.";
            // 
            // addProductButton
            // 
            addProductButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addProductButton.BackColor = Color.FromArgb(31, 83, 106);
            addProductButton.FlatAppearance.BorderSize = 0;
            addProductButton.FlatStyle = FlatStyle.Flat;
            addProductButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            addProductButton.ForeColor = Color.White;
            addProductButton.Location = new Point(774, 13);
            addProductButton.Name = "addProductButton";
            addProductButton.Size = new Size(112, 32);
            addProductButton.TabIndex = 2;
            addProductButton.Text = "+ Add Product";
            addProductButton.UseVisualStyleBackColor = false;
            addProductButton.Click += addProductButton_Click;
            // 
            // addMenuButton
            // 
            addMenuButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addMenuButton.BackColor = Color.FromArgb(0, 151, 105);
            addMenuButton.FlatAppearance.BorderSize = 0;
            addMenuButton.FlatStyle = FlatStyle.Flat;
            addMenuButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            addMenuButton.ForeColor = Color.White;
            addMenuButton.Location = new Point(894, 13);
            addMenuButton.Name = "addMenuButton";
            addMenuButton.Size = new Size(126, 32);
            addMenuButton.TabIndex = 3;
            addMenuButton.Text = "+ Add Menu Item";
            addMenuButton.UseVisualStyleBackColor = false;
            addMenuButton.Click += addMenuButton_Click;
            // 
            // productSearchTextBox
            // 
            productSearchTextBox.BackColor = Color.White;
            productSearchTextBox.BorderStyle = BorderStyle.FixedSingle;
            productSearchTextBox.Font = new Font("Segoe UI", 9F);
            productSearchTextBox.Location = new Point(20, 75);
            productSearchTextBox.Name = "productSearchTextBox";
            productSearchTextBox.PlaceholderText = "Search by name, description, or category...";
            productSearchTextBox.Size = new Size(460, 23);
            productSearchTextBox.TabIndex = 4;
            productSearchTextBox.TextChanged += productSearchTextBox_TextChanged;
            // 
            // productCategoryComboBox
            // 
            productCategoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            productCategoryComboBox.FormattingEnabled = true;
            productCategoryComboBox.Items.AddRange(new object[] { "All categories", "Meals", "Drinks", "Add-ons", "Desserts" });
            productCategoryComboBox.Location = new Point(486, 75);
            productCategoryComboBox.Name = "productCategoryComboBox";
            productCategoryComboBox.Size = new Size(180, 23);
            productCategoryComboBox.TabIndex = 5;
            productCategoryComboBox.SelectedIndexChanged += productCategoryComboBox_SelectedIndexChanged;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(207, 220, 224);
            ClientSize = new Size(1040, 700);
            Controls.Add(productContentPanel);
            Controls.Add(dashboardContentPanel);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(850, 600);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UrbanSilog Inventory";
            headerPanel.ResumeLayout(false);
            profilePanel.ResumeLayout(false);
            navigationPanel.ResumeLayout(false);
            dashboardContentPanel.ResumeLayout(false);
            dashboardCardsLayout.ResumeLayout(false);
            dailySalesCard.ResumeLayout(false);
            totalProductCard.ResumeLayout(false);
            stockOnHandCard.ResumeLayout(false);
            criticalItemsCard.ResumeLayout(false);
            productContentPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)productGridView).EndInit();
            productFooterPanel.ResumeLayout(false);
            productToolbarPanel.ResumeLayout(false);
            productToolbarPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}
