namespace UrbanSilogRemake
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel titleBarPanel = null!;
        private Label brandMarkLabel = null!;
        private Label windowTitleLabel = null!;
        private Button closeButton = null!;
        private Label logoLabel = null!;
        private Label logoAccentLabel = null!;
        private Label loginHeadingLabel = null!;
        private Label usernameIconLabel = null!;
        private TextBox usernameTextBox = null!;
        private Label passwordIconLabel = null!;
        private TextBox passwordTextBox = null!;
        private Button loginButton = null!;
        private Button cancelButton = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            titleBarPanel = new Panel();
            brandMarkLabel = new Label();
            windowTitleLabel = new Label();
            closeButton = new Button();
            logoLabel = new Label();
            logoAccentLabel = new Label();
            loginHeadingLabel = new Label();
            usernameIconLabel = new Label();
            usernameTextBox = new TextBox();
            passwordIconLabel = new Label();
            passwordTextBox = new TextBox();
            loginButton = new Button();
            cancelButton = new Button();
            titleBarPanel.SuspendLayout();
            SuspendLayout();
            // 
            // titleBarPanel
            // 
            titleBarPanel.BackColor = Color.FromArgb(44, 104, 119);
            titleBarPanel.Controls.Add(brandMarkLabel);
            titleBarPanel.Controls.Add(windowTitleLabel);
            titleBarPanel.Controls.Add(closeButton);
            titleBarPanel.Dock = DockStyle.Top;
            titleBarPanel.Location = new Point(0, 0);
            titleBarPanel.Name = "titleBarPanel";
            titleBarPanel.Size = new Size(600, 36);
            titleBarPanel.TabIndex = 0;
            // 
            // brandMarkLabel
            // 
            brandMarkLabel.BackColor = Color.FromArgb(228, 185, 48);
            brandMarkLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            brandMarkLabel.ForeColor = Color.FromArgb(33, 54, 59);
            brandMarkLabel.Location = new Point(12, 7);
            brandMarkLabel.Name = "brandMarkLabel";
            brandMarkLabel.Size = new Size(27, 22);
            brandMarkLabel.TabIndex = 0;
            brandMarkLabel.Text = "US";
            brandMarkLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // windowTitleLabel
            // 
            windowTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            windowTitleLabel.ForeColor = Color.White;
            windowTitleLabel.Location = new Point(47, 0);
            windowTitleLabel.Name = "windowTitleLabel";
            windowTitleLabel.Size = new Size(150, 36);
            windowTitleLabel.TabIndex = 1;
            windowTitleLabel.Text = "Urban Silog";
            windowTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // closeButton
            // 
            closeButton.BackColor = Color.FromArgb(44, 104, 119);
            closeButton.Cursor = Cursors.Hand;
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 62, 54);
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.Font = new Font("Segoe UI Light", 20F);
            closeButton.ForeColor = Color.White;
            closeButton.Location = new Point(560, 0);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(40, 36);
            closeButton.TabIndex = 2;
            closeButton.TabStop = false;
            closeButton.Text = "×";
            closeButton.UseVisualStyleBackColor = false;
            // 
            // logoLabel
            // 
            logoLabel.BackColor = Color.Transparent;
            logoLabel.Font = new Font("Arial Black", 29F, FontStyle.Bold | FontStyle.Italic);
            logoLabel.ForeColor = Color.FromArgb(27, 44, 57);
            logoLabel.Location = new Point(135, 70);
            logoLabel.Name = "logoLabel";
            logoLabel.Size = new Size(330, 58);
            logoLabel.TabIndex = 1;
            logoLabel.Text = "URBAN";
            logoLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logoAccentLabel
            // 
            logoAccentLabel.BackColor = Color.Transparent;
            logoAccentLabel.Font = new Font("Arial Black", 25F, FontStyle.Bold | FontStyle.Italic);
            logoAccentLabel.ForeColor = Color.FromArgb(232, 187, 40);
            logoAccentLabel.Location = new Point(175, 113);
            logoAccentLabel.Name = "logoAccentLabel";
            logoAccentLabel.Size = new Size(250, 48);
            logoAccentLabel.TabIndex = 2;
            logoAccentLabel.Text = "SILOG";
            logoAccentLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // loginHeadingLabel
            // 
            loginHeadingLabel.BackColor = Color.Transparent;
            loginHeadingLabel.Font = new Font("Georgia", 16F, FontStyle.Bold);
            loginHeadingLabel.ForeColor = Color.FromArgb(35, 29, 22);
            loginHeadingLabel.Location = new Point(190, 185);
            loginHeadingLabel.Name = "loginHeadingLabel";
            loginHeadingLabel.Size = new Size(220, 32);
            loginHeadingLabel.TabIndex = 3;
            loginHeadingLabel.Text = "Login";
            loginHeadingLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // usernameIconLabel
            // 
            usernameIconLabel.BackColor = Color.Transparent;
            usernameIconLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            usernameIconLabel.ForeColor = Color.FromArgb(44, 104, 119);
            usernameIconLabel.Location = new Point(197, 230);
            usernameIconLabel.Name = "usernameIconLabel";
            usernameIconLabel.Size = new Size(24, 27);
            usernameIconLabel.TabIndex = 4;
            usernameIconLabel.Text = "U";
            usernameIconLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // usernameTextBox
            // 
            usernameTextBox.BackColor = Color.White;
            usernameTextBox.BorderStyle = BorderStyle.FixedSingle;
            usernameTextBox.Font = new Font("Segoe UI", 9F);
            usernameTextBox.Location = new Point(225, 228);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.PlaceholderText = "Username";
            usernameTextBox.Size = new Size(185, 23);
            usernameTextBox.TabIndex = 0;
            // 
            // passwordIconLabel
            // 
            passwordIconLabel.BackColor = Color.Transparent;
            passwordIconLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            passwordIconLabel.ForeColor = Color.FromArgb(44, 104, 119);
            passwordIconLabel.Location = new Point(197, 269);
            passwordIconLabel.Name = "passwordIconLabel";
            passwordIconLabel.Size = new Size(24, 27);
            passwordIconLabel.TabIndex = 5;
            passwordIconLabel.Text = "K";
            passwordIconLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // passwordTextBox
            // 
            passwordTextBox.BackColor = Color.White;
            passwordTextBox.BorderStyle = BorderStyle.FixedSingle;
            passwordTextBox.Font = new Font("Segoe UI", 9F);
            passwordTextBox.Location = new Point(225, 267);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PlaceholderText = "Password";
            passwordTextBox.Size = new Size(185, 23);
            passwordTextBox.TabIndex = 1;
            passwordTextBox.UseSystemPasswordChar = true;
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.FromArgb(112, 108, 99);
            loginButton.Cursor = Cursors.Hand;
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.Font = new Font("Georgia", 9F);
            loginButton.ForeColor = Color.White;
            loginButton.Location = new Point(210, 311);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(180, 31);
            loginButton.TabIndex = 2;
            loginButton.Text = "Login";
            loginButton.UseVisualStyleBackColor = false;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.FromArgb(16, 15, 13);
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.Font = new Font("Georgia", 9F);
            cancelButton.ForeColor = Color.White;
            cancelButton.Location = new Point(210, 348);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(180, 31);
            cancelButton.TabIndex = 3;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 202, 151);
            ClientSize = new Size(600, 440);
            Controls.Add(cancelButton);
            Controls.Add(loginButton);
            Controls.Add(passwordTextBox);
            Controls.Add(passwordIconLabel);
            Controls.Add(usernameTextBox);
            Controls.Add(usernameIconLabel);
            Controls.Add(loginHeadingLabel);
            Controls.Add(logoAccentLabel);
            Controls.Add(logoLabel);
            Controls.Add(titleBarPanel);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MaximumSize = new Size(600, 440);
            MinimumSize = new Size(600, 440);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Urban Silog";
            titleBarPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
