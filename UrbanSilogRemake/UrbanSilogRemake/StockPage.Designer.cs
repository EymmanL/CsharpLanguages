namespace UrbanSilogRemake
{
    partial class StockPage
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel headerPanel = null!;
        private Label titleLabel = null!;
        private Label helpLabel = null!;
        private Label searchLabel = null!;
        private TextBox searchTextBox = null!;
        private Label summaryLabel = null!;
        private DataGridView stockGridView = null!;
        private DataGridViewTextBoxColumn productColumn = null!;
        private DataGridViewTextBoxColumn categoryColumn = null!;
        private DataGridViewTextBoxColumn quantityColumn = null!;
        private DataGridViewTextBoxColumn reorderColumn = null!;
        private DataGridViewTextBoxColumn statusColumn = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            headerPanel = new Panel();
            titleLabel = new Label();
            helpLabel = new Label();
            searchLabel = new Label();
            searchTextBox = new TextBox();
            summaryLabel = new Label();
            stockGridView = new DataGridView();
            productColumn = new DataGridViewTextBoxColumn();
            categoryColumn = new DataGridViewTextBoxColumn();
            quantityColumn = new DataGridViewTextBoxColumn();
            reorderColumn = new DataGridViewTextBoxColumn();
            statusColumn = new DataGridViewTextBoxColumn();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)stockGridView).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(31, 83, 106);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(920, 48);
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(31, 83, 106);
            titleLabel.Location = new Point(20, 12);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(280, 28);
            titleLabel.Text = "In Stock";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // helpLabel
            // 
            helpLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            helpLabel.ForeColor = Color.FromArgb(87, 105, 112);
            helpLabel.Location = new Point(24, 62);
            helpLabel.Size = new Size(872, 22);
            helpLabel.Text = "Review current quantities and low-stock alerts. Edit the On hand column to record a count.";
            // 
            // searchLabel
            // 
            searchLabel.Location = new Point(24, 98);
            searchLabel.Size = new Size(60, 25);
            searchLabel.Text = "Search";
            searchLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // searchTextBox
            // 
            searchTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchTextBox.Location = new Point(88, 98);
            searchTextBox.PlaceholderText = "Product name or category";
            searchTextBox.Size = new Size(808, 23);
            searchTextBox.TextChanged += searchTextBox_TextChanged;
            // 
            // stockGridView
            // 
            stockGridView.AllowUserToAddRows = false;
            stockGridView.AllowUserToDeleteRows = false;
            stockGridView.AllowUserToResizeRows = false;
            stockGridView.AutoGenerateColumns = false;
            stockGridView.BackgroundColor = Color.White;
            stockGridView.BorderStyle = BorderStyle.None;
            stockGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            stockGridView.ColumnHeadersHeight = 36;
            stockGridView.Columns.AddRange(new DataGridViewColumn[] { productColumn, categoryColumn, quantityColumn, reorderColumn, statusColumn });
            stockGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            stockGridView.EnableHeadersVisualStyles = false;
            stockGridView.GridColor = Color.FromArgb(216, 226, 229);
            stockGridView.Location = new Point(24, 138);
            stockGridView.Name = "stockGridView";
            stockGridView.RowHeadersVisible = false;
            stockGridView.RowTemplate.Height = 34;
            stockGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            stockGridView.Size = new Size(872, 450);
            stockGridView.CellEndEdit += stockGridView_CellEndEdit;
            stockGridView.DataError += stockGridView_DataError;
            // 
            // productColumn
            // 
            productColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            productColumn.DataPropertyName = "Name";
            productColumn.HeaderText = "Product";
            productColumn.ReadOnly = true;
            productColumn.Name = "productColumn";
            // 
            // categoryColumn
            // 
            categoryColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            categoryColumn.DataPropertyName = "Category";
            categoryColumn.HeaderText = "Category";
            categoryColumn.ReadOnly = true;
            categoryColumn.Name = "categoryColumn";
            // 
            // quantityColumn
            // 
            quantityColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            quantityColumn.DataPropertyName = "Stock";
            quantityColumn.HeaderText = "On hand (edit)";
            quantityColumn.Name = "quantityColumn";
            quantityColumn.ValueType = typeof(int);
            // 
            // reorderColumn
            // 
            reorderColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            reorderColumn.DataPropertyName = "ReorderLevel";
            reorderColumn.HeaderText = "Alert at";
            reorderColumn.ReadOnly = true;
            reorderColumn.Name = "reorderColumn";
            // 
            // statusColumn
            // 
            statusColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            statusColumn.HeaderText = "Status";
            statusColumn.ReadOnly = true;
            statusColumn.Name = "statusColumn";
            // 
            // summaryLabel
            // 
            summaryLabel.Dock = DockStyle.Bottom;
            summaryLabel.ForeColor = Color.FromArgb(31, 83, 106);
            summaryLabel.Padding = new Padding(16, 0, 0, 0);
            summaryLabel.Size = new Size(920, 32);
            summaryLabel.Text = "0 products";
            summaryLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // StockPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(230, 237, 239);
            Controls.Add(stockGridView);
            Controls.Add(summaryLabel);
            Controls.Add(searchTextBox);
            Controls.Add(searchLabel);
            Controls.Add(helpLabel);
            Controls.Add(titleLabel);
            Name = "StockPage";
            Size = new Size(920, 620);
            headerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)stockGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
    }
}
