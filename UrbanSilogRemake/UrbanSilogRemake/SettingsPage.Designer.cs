namespace UrbanSilogRemake
{
    partial class SettingsPage
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel headerPanel = null!;
        private Label titleLabel = null!;
        private Label helpLabel = null!;
        private Label storeNameLabel = null!;
        private TextBox storeNameTextBox = null!;
        private Label storeAddressLabel = null!;
        private TextBox storeAddressTextBox = null!;
        private Label contactNumberLabel = null!;
        private TextBox contactNumberTextBox = null!;
        private Label defaultAlertLabel = null!;
        private NumericUpDown defaultAlertNumericUpDown = null!;
        private Button saveSettingsButton = null!;
        private Button cancelButton = null!;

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
            storeNameLabel = new Label();
            storeNameTextBox = new TextBox();
            storeAddressLabel = new Label();
            storeAddressTextBox = new TextBox();
            contactNumberLabel = new Label();
            contactNumberTextBox = new TextBox();
            defaultAlertLabel = new Label();
            defaultAlertNumericUpDown = new NumericUpDown();
            saveSettingsButton = new Button();
            cancelButton = new Button();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)defaultAlertNumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(31, 83, 106);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Size = new Size(720, 48);
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(31, 83, 106);
            titleLabel.Location = new Point(20, 12);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(280, 28);
            titleLabel.Text = "Store Settings";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // helpLabel
            // 
            helpLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            helpLabel.ForeColor = Color.FromArgb(87, 105, 112);
            helpLabel.Location = new Point(28, 62);
            helpLabel.Size = new Size(664, 36);
            helpLabel.Text = "Update store details and the default low-stock alert for new products. Changes are temporary for this session.";
            // 
            // storeNameLabel
            // 
            storeNameLabel.Location = new Point(32, 122);
            storeNameLabel.Size = new Size(155, 26);
            storeNameLabel.Text = "Store name";
            storeNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // storeNameTextBox
            // 
            storeNameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            storeNameTextBox.Location = new Point(195, 122);
            storeNameTextBox.Size = new Size(485, 23);
            // 
            // storeAddressLabel
            // 
            storeAddressLabel.Location = new Point(32, 166);
            storeAddressLabel.Size = new Size(155, 26);
            storeAddressLabel.Text = "Store address";
            storeAddressLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // storeAddressTextBox
            // 
            storeAddressTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            storeAddressTextBox.Location = new Point(195, 166);
            storeAddressTextBox.PlaceholderText = "Enter store address";
            storeAddressTextBox.Size = new Size(485, 23);
            // 
            // contactNumberLabel
            // 
            contactNumberLabel.Location = new Point(32, 210);
            contactNumberLabel.Size = new Size(155, 26);
            contactNumberLabel.Text = "Contact number";
            contactNumberLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // contactNumberTextBox
            // 
            contactNumberTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            contactNumberTextBox.Location = new Point(195, 210);
            contactNumberTextBox.PlaceholderText = "Enter contact number";
            contactNumberTextBox.Size = new Size(485, 23);
            // 
            // defaultAlertLabel
            // 
            defaultAlertLabel.Location = new Point(32, 254);
            defaultAlertLabel.Size = new Size(155, 26);
            defaultAlertLabel.Text = "Low-stock alert for new items";
            defaultAlertLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // defaultAlertNumericUpDown
            // 
            defaultAlertNumericUpDown.Location = new Point(195, 254);
            defaultAlertNumericUpDown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            defaultAlertNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            defaultAlertNumericUpDown.Size = new Size(140, 23);
            defaultAlertNumericUpDown.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // saveSettingsButton
            // 
            saveSettingsButton.BackColor = Color.FromArgb(31, 83, 106);
            saveSettingsButton.FlatAppearance.BorderSize = 0;
            saveSettingsButton.FlatStyle = FlatStyle.Flat;
            saveSettingsButton.ForeColor = Color.White;
            saveSettingsButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveSettingsButton.Location = new Point(658, 550);
            saveSettingsButton.Size = new Size(110, 34);
            saveSettingsButton.Text = "Save";
            saveSettingsButton.UseVisualStyleBackColor = false;
            saveSettingsButton.Click += saveSettingsButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Visible = false;
            // 
            // SettingsPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(230, 237, 239);
            Controls.Add(saveSettingsButton);
            Controls.Add(defaultAlertNumericUpDown);
            Controls.Add(defaultAlertLabel);
            Controls.Add(contactNumberTextBox);
            Controls.Add(contactNumberLabel);
            Controls.Add(storeAddressTextBox);
            Controls.Add(storeAddressLabel);
            Controls.Add(storeNameTextBox);
            Controls.Add(storeNameLabel);
            Controls.Add(helpLabel);
            Controls.Add(titleLabel);
            Name = "SettingsPage";
            Size = new Size(920, 620);
            headerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)defaultAlertNumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
    }
}
