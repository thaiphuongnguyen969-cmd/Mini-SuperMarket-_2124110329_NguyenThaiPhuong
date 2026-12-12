namespace MiniSupermarket.WinForms
{
    public sealed class FormMainMenu : Form
    {
        public FormMainMenu()
        {
            Text = "MiniSupermarket - Chọn phân hệ";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(380, 190);

            var roleLabel = new Label
            {
                Text = $"Đang đăng nhập: {SessionManager.CurrentRole}",
                AutoSize = true,
                Location = new Point(25, 20)
            };
            var categoriesButton = new Button
            {
                Text = "Quản lý nhóm hàng",
                Location = new Point(25, 65),
                Size = new Size(155, 55)
            };
            categoriesButton.Click += (_, _) =>
            {
                using var form = new FormCategoryManagement();
                form.ShowDialog(this);
            };

            var customersButton = new Button
            {
                Text = "Quản lý khách hàng",
                Location = new Point(200, 65),
                Size = new Size(155, 55)
            };
            customersButton.Click += (_, _) =>
            {
                using var form = new FormCustomerManagement();
                form.ShowDialog(this);
            };

            Controls.AddRange(new Control[] { roleLabel, categoriesButton, customersButton });
        }
    }
}
