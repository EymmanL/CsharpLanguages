namespace UrbanSilogRemake
{
    public partial class SettingsPage : UserControl
    {
        public event EventHandler? SettingsSaved;

        public SettingsPage(string storeName, string storeAddress, string contactNumber, int defaultReorderLevel)
        {
            InitializeComponent();
            storeNameTextBox.Text = storeName;
            storeAddressTextBox.Text = storeAddress;
            contactNumberTextBox.Text = contactNumber;
            defaultAlertNumericUpDown.Value = Math.Clamp(defaultReorderLevel, (int)defaultAlertNumericUpDown.Minimum, (int)defaultAlertNumericUpDown.Maximum);
        }

        public string StoreName => storeNameTextBox.Text.Trim();
        public string StoreAddress => storeAddressTextBox.Text.Trim();
        public string ContactNumber => contactNumberTextBox.Text.Trim();
        public int DefaultReorderLevel => (int)defaultAlertNumericUpDown.Value;

        private void saveSettingsButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(StoreName))
            {
                MessageBox.Show(this, "Enter a store name before saving.", "Store name required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                storeNameTextBox.Focus();
                return;
            }

            SettingsSaved?.Invoke(this, EventArgs.Empty);
            saveSettingsButton.Text = "Saved";
        }
    }
}
