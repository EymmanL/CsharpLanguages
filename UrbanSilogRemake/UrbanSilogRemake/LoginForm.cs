using System.Drawing;
using System.Windows.Forms;

namespace UrbanSilogRemake
{
    public partial class LoginForm : Form
    {
        private bool _dragging;
        private Point _dragCursor;
        private Point _dragForm;

        public LoginForm()
        {
            InitializeComponent();
            titleBarPanel.MouseDown += BeginWindowDrag;
            titleBarPanel.MouseMove += MoveWindow;
            titleBarPanel.MouseUp += EndWindowDrag;
            windowTitleLabel.MouseDown += BeginWindowDrag;
            windowTitleLabel.MouseMove += MoveWindow;
            windowTitleLabel.MouseUp += EndWindowDrag;
            closeButton.Click += (_, _) => Close();
            loginButton.Click += LoginButton_Click;
            cancelButton.Click += (_, _) => Close();
            AcceptButton = loginButton;
            CancelButton = cancelButton;
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            var isValidUsername = string.Equals(usernameTextBox.Text.Trim(), "admin", StringComparison.OrdinalIgnoreCase);
            var isValidPassword = string.Equals(passwordTextBox.Text, "admin", StringComparison.Ordinal);

            if (!isValidUsername || !isValidPassword)
            {
                MessageBox.Show(this, "Invalid username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Clear();
                passwordTextBox.Focus();
                return;
            }

            using var dashboard = new DashboardForm();
            dashboard.ShowDialog(this);
        }

        private void BeginWindowDrag(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            _dragging = true;
            _dragCursor = Cursor.Position;
            _dragForm = Location;
        }

        private void MoveWindow(object? sender, MouseEventArgs e)
        {
            if (!_dragging)
                return;

            var cursor = Cursor.Position;
            Location = new Point(_dragForm.X + cursor.X - _dragCursor.X, _dragForm.Y + cursor.Y - _dragCursor.Y);
        }

        private void EndWindowDrag(object? sender, MouseEventArgs e)
        {
            _dragging = false;
        }
    }
}
