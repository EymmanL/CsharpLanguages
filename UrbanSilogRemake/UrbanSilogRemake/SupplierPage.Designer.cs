namespace UrbanSilogRemake
{
    partial class SupplierPage
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel headerPanel = null!;
        private Label titleLabel = null!;
        private Label helpLabel = null!;
        private Button addSupplierButton = null!;
        private Button removeSupplierButton = null!;
        private DataGridView supplierGridView = null!;
        private DataGridViewTextBoxColumn companyColumn = null!;
        private DataGridViewTextBoxColumn contactColumn = null!;
        private DataGridViewTextBoxColumn phoneColumn = null!;
        private DataGridViewTextBoxColumn emailColumn = null!;
        private DataGridViewTextBoxColumn suppliesColumn = null!;
        private Label supplierCountLabel = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            headerPanel = new Panel();
            titleLabel = new Label();
            helpLabel = new Label();
            addSupplierButton = new Button();
            removeSupplierButton = new Button();
            supplierGridView = new DataGridView();
            companyColumn = new DataGridViewTextBoxColumn();
            contactColumn = new DataGridViewTextBoxColumn();
            phoneColumn = new DataGridViewTextBoxColumn();
            emailColumn = new DataGridViewTextBoxColumn();
            suppliesColumn = new DataGridViewTextBoxColumn();
            supplierCountLabel = new Label();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)supplierGridView).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(31, 83, 106);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Size = new Size(920, 48);
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(31, 83, 106);
            titleLabel.Location = new Point(20, 12);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(300, 28);
            titleLabel.Text = "Supplier Directory";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // helpLabel
            // 
            helpLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            helpLabel.ForeColor = Color.FromArgb(87, 105, 112);
            helpLabel.Location = new Point(24, 62);
            helpLabel.Size = new Size(872, 22);
            helpLabel.Text = "Keep supplier contact details and the products they provide in one place. Click a cell to edit.";
            // 
            // addSupplierButton
            // 
            addSupplierButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addSupplierButton.BackColor = Color.FromArgb(31, 83, 106);
            addSupplierButton.FlatAppearance.BorderSize = 0;
            addSupplierButton.FlatStyle = FlatStyle.Flat;
            addSupplierButton.ForeColor = Color.White;
            addSupplierButton.Location = new Point(650, 96);
            addSupplierButton.Size = new Size(120, 34);
            addSupplierButton.Text = "+ Add Supplier";
            addSupplierButton.UseVisualStyleBackColor = false;
            addSupplierButton.Click += addSupplierButton_Click;
            // 
            // removeSupplierButton
            // 
            removeSupplierButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            removeSupplierButton.FlatStyle = FlatStyle.Flat;
            removeSupplierButton.Location = new Point(780, 96);
            removeSupplierButton.Size = new Size(116, 34);
            removeSupplierButton.Text = "Remove Selected";
            removeSupplierButton.Click += removeSupplierButton_Click;
            // 
            // supplierGridView
            // 
            supplierGridView.AllowUserToAddRows = false;
            supplierGridView.AllowUserToDeleteRows = false;
            supplierGridView.AllowUserToResizeRows = false;
            supplierGridView.AutoGenerateColumns = false;
            supplierGridView.BackgroundColor = Color.White;
            supplierGridView.BorderStyle = BorderStyle.None;
            supplierGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            supplierGridView.ColumnHeadersHeight = 36;
            supplierGridView.Columns.AddRange(new DataGridViewColumn[] { companyColumn, contactColumn, phoneColumn, emailColumn, suppliesColumn });
            supplierGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            supplierGridView.EnableHeadersVisualStyles = false;
            supplierGridView.GridColor = Color.FromArgb(216, 226, 229);
            supplierGridView.Location = new Point(24, 146);
            supplierGridView.Name = "supplierGridView";
            supplierGridView.RowHeadersVisible = false;
            supplierGridView.RowTemplate.Height = 34;
            supplierGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            supplierGridView.Size = new Size(872, 442);
            supplierGridView.CellEndEdit += supplierGridView_CellEndEdit;
            // 
            // companyColumn
            // 
            companyColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            companyColumn.DataPropertyName = "Company";
            companyColumn.HeaderText = "Supplier";
            companyColumn.Name = "companyColumn";
            // 
            // contactColumn
            // 
            contactColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            contactColumn.DataPropertyName = "Contact";
            contactColumn.HeaderText = "Contact person";
            contactColumn.Name = "contactColumn";
            // 
            // phoneColumn
            // 
            phoneColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            phoneColumn.DataPropertyName = "Phone";
            phoneColumn.HeaderText = "Phone";
            phoneColumn.Name = "phoneColumn";
            // 
            // emailColumn
            // 
            emailColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            emailColumn.DataPropertyName = "Email";
            emailColumn.HeaderText = "Email";
            emailColumn.Name = "emailColumn";
            // 
            // suppliesColumn
            // 
            suppliesColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            suppliesColumn.DataPropertyName = "Supplies";
            suppliesColumn.HeaderText = "Supplies";
            suppliesColumn.Name = "suppliesColumn";
            // 
            // supplierCountLabel
            // 
            supplierCountLabel.Dock = DockStyle.Bottom;
            supplierCountLabel.ForeColor = Color.FromArgb(31, 83, 106);
            supplierCountLabel.Padding = new Padding(16, 0, 0, 0);
            supplierCountLabel.Size = new Size(920, 32);
            supplierCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SupplierPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(230, 237, 239);
            Controls.Add(supplierGridView);
            Controls.Add(supplierCountLabel);
            Controls.Add(removeSupplierButton);
            Controls.Add(addSupplierButton);
            Controls.Add(helpLabel);
            Controls.Add(titleLabel);
            Name = "SupplierPage";
            Size = new Size(920, 620);
            headerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)supplierGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
    }
}
