using System;
using System.Drawing;
using System.Windows.Forms;

namespace PassWorlManager
{
    public class EditCredentialForm : Form
    {
        private TextBox txtPlatform;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnOk;
        private Button btnCancel;

        public string Platform => txtPlatform.Text.Trim();
        public string Login => txtLogin.Text.Trim();
        public string Password => txtPassword.Text;

        public EditCredentialForm(string platform, string login, string password)
        {
            InitializeComponent();

            txtPlatform.Text = platform;
            txtLogin.Text = login;
            txtPassword.Text = password;
        }

        private void InitializeComponent()
        {
            this.Text = "Edite";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.ClientSize = new Size(420, 190);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var lblPlatform = new Label { Text = "Platform:", Location = new Point(12, 12), AutoSize = true };
            txtPlatform = new TextBox { Location = new Point(100, 8), Size = new Size(300, 23) };

            var lblLogin = new Label { Text = "Login:", Location = new Point(12, 48), AutoSize = true };
            txtLogin = new TextBox { Location = new Point(100, 44), Size = new Size(300, 23) };

            var lblPassword = new Label { Text = "Password:", Location = new Point(12, 84), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(100, 80), Size = new Size(300, 23) };

            btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(220, 120), Size = new Size(80, 30) };
            btnOk.Click += BtnOk_Click;
            btnCancel = new Button { Text = "Decline", DialogResult = DialogResult.Cancel, Location = new Point(308, 120), Size = new Size(80, 30) };

            this.Controls.AddRange(new Control[] { lblPlatform, txtPlatform, lblLogin, txtLogin, lblPassword, txtPassword, btnOk, btnCancel });
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlatform.Text) || string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Platform i login cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }
        }
    }
}