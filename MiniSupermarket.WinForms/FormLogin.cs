namespace MiniSupermarket.WinForms
{
    public sealed class FormLogin : Form
    {
        private readonly TextBox _usernameTextBox = new();
        private readonly TextBox _passwordTextBox = new();
        private readonly Button _loginButton = new();

        public FormLogin()
        {
            Text = "Đăng nhập hệ thống siêu thị mini";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(390, 210);

            var title = new Label
            {
                Text = "ĐĂNG NHẬP HỆ THỐNG",
                AutoSize = true,
                Font = new Font(Font, FontStyle.Bold),
                Location = new Point(105, 20)
            };
            var usernameLabel = new Label
            {
                Text = "Tài khoản:",
                AutoSize = true,
                Location = new Point(35, 70)
            };
            _usernameTextBox.Location = new Point(130, 66);
            _usernameTextBox.Size = new Size(220, 27);
            var passwordLabel = new Label
            {
                Text = "Mật khẩu:",
                AutoSize = true,
                Location = new Point(35, 110)
            };
            _passwordTextBox.Location = new Point(130, 106);
            _passwordTextBox.Size = new Size(220, 27);
            _passwordTextBox.UseSystemPasswordChar = true;
            _loginButton.Text = "Đăng nhập hệ thống";
            _loginButton.Location = new Point(130, 150);
            _loginButton.Size = new Size(220, 34);
            _loginButton.Click += LoginButton_Click;

            Controls.AddRange(new Control[]
            {
                title, usernameLabel, _usernameTextBox, passwordLabel,
                _passwordTextBox, _loginButton
            });
            AcceptButton = _loginButton;
        }

        private async void LoginButton_Click(object? sender, EventArgs e)
        {
            string username = _usernameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(_passwordTextBox.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _loginButton.Enabled = false;
            bool authenticated;
            try
            {
                authenticated = await ApiClientService.LoginAsync(username, _passwordTextBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể đăng nhập vào Server: " + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                _loginButton.Enabled = true;
            }

            if (!authenticated)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Hide();
            using (var mainMenu = new FormMainMenu())
            {
                mainMenu.ShowDialog(this);
            }
            ApiClientService.Logout();
            Close();
        }
    }
}
