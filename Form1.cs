using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using PassWorlManager.Models;

namespace PassWorlManager
{
    public partial class Form1 : Form
    {
        private generatepassword? form2;

        private TableLayoutPanel tableLayout;
        private Panel leftPanel;
        private Panel rightPanel;
        private DataGridView dataGridViewSaved;
        private Button copyPasswordButton;
        private Button editPasswordButton;
        private Button deletePasswordButton;
        private readonly List<Credential> credentials = new();

        private static string DataFilePath
            => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PassWorlManager", "credentials.dat");

        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("PassWorlManager_v1_entropy");

        public Form1()
        {
            InitializeComponent();
            InitializeLayout();
            LoadCredentials();
        }

        private void InitializeLayout()
        {
            tableLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            leftPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };

            copyPasswordButton = new Button { Text = "Copy Password", Size = new Size(120, 30) };
            copyPasswordButton.Click += CopyPasswordButton_Click;
            editPasswordButton = new Button { Text = "Edit", Size = new Size(120, 30) };
            editPasswordButton.Click += EditPasswordButton_Click;
            deletePasswordButton = new Button { Text = "Delete", Size = new Size(120, 30) };
            deletePasswordButton.Click += DeletePasswordButton_Click;

            dataGridViewSaved = new DataGridView
            {
                Name = "dataGridViewSaved",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false
            };
            dataGridViewSaved.Columns.Add("Platform", "Platform");
            dataGridViewSaved.Columns.Add("Login", "Login");
            dataGridViewSaved.Columns.Add("Password", "Password");

            leftPanel.Controls.Add(dataGridViewSaved);
            dataGridViewSaved.BringToFront();

            rightPanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };

            tableLayout.Controls.Add(leftPanel, 0, 0);
            tableLayout.Controls.Add(rightPanel, 1, 0);

            var existing = this.Controls.Cast<Control>().ToList();
            this.Controls.Add(tableLayout);

            foreach (var ctl in existing)
            {
                if (ctl == tableLayout) continue;
                this.Controls.Remove(ctl);
                rightPanel.Controls.Add(ctl);
            }

            PositionActionButtonsRelativeToPasswordCreator();
            rightPanel.Resize += (s, e) => PositionActionButtonsRelativeToPasswordCreator();

            dataGridViewSaved.BringToFront();
        }


        private void PositionActionButtonsRelativeToPasswordCreator()
        {
            var passwordCreator = rightPanel.Controls.Cast<Control>()
                .FirstOrDefault(c => string.Equals(c.Name, "buttonPassCreator", StringComparison.OrdinalIgnoreCase));

            var buttons = new Control[] { copyPasswordButton, editPasswordButton, deletePasswordButton };
            int spacing = 8;

            if (passwordCreator != null)
            {

                foreach (var b in buttons)
                    if (!rightPanel.Controls.Contains(b))
                        rightPanel.Controls.Add(b);

                int centerX = passwordCreator.Left + passwordCreator.Width / 2;
                int y = passwordCreator.Bottom + 6;
                foreach (var b in buttons)
                {
                    int x = centerX - b.Width / 2;
                    x = Math.Max(0, Math.Min(x, Math.Max(0, rightPanel.ClientSize.Width - b.Width)));
                    b.Location = new Point(x, y);
                    b.Anchor = AnchorStyles.Top;
                    b.Visible = true;
                    y += b.Height + spacing;
                }

                foreach (var b in buttons)
                    if (leftPanel.Controls.Contains(b))
                        leftPanel.Controls.Remove(b);
            }
            else
            {
                foreach (var b in buttons)
                    if (rightPanel.Controls.Contains(b))
                        rightPanel.Controls.Remove(b);

                var topPanel = leftPanel.Controls.OfType<Panel>().FirstOrDefault(p => p.Name == "ActionTopPanel");
                if (topPanel == null)
                {
                    topPanel = new Panel { Name = "ActionTopPanel", Dock = DockStyle.Top, Height = 120 };
                    leftPanel.Controls.Add(topPanel);
                    topPanel.BringToFront();
                }
                topPanel.Controls.Clear();
                int y = 6;
                foreach (var b in buttons)
                {
                    b.Location = new Point((topPanel.ClientSize.Width - b.Width) / 2, y);
                    b.Anchor = AnchorStyles.Top;
                    topPanel.Controls.Add(b);
                    y += b.Height + spacing;
                }
            }
        }

        private void CopyPasswordButton_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show("Chose password to copy.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (row.Tag is Credential cred)
            {
                try
                {
                    Clipboard.SetText(cred.Password);
                    MessageBox.Show("Password copied.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cannot Copy: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeletePasswordButton_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show("Delete Password.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cred = row.Tag as Credential;
            if (cred == null)
            {
                MessageBox.Show("Cannot find password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var dr = MessageBox.Show($"Delete password '{cred.Platform}' and login '{cred.Login}'?", "Accept", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            if (credentials.Contains(cred)) credentials.Remove(cred);
            dataGridViewSaved.Rows.Remove(row);
            SaveCredentials();
        }

        private void EditPasswordButton_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show("Edit Password.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (row.Tag is not Credential cred)
            {
                MessageBox.Show("Cannot find password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var editForm = new EditCredentialForm(cred.Platform, cred.Login, cred.Password);
            if (editForm.ShowDialog(this) != DialogResult.OK) return;

            cred.Platform = editForm.Platform;
            cred.Login = editForm.Login;
            cred.Password = editForm.Password;

            row.Cells[0].Value = cred.Platform;
            row.Cells[1].Value = cred.Login;
            row.Cells[2].Value = MaskPassword(cred.Password);

            SaveCredentials();
        }

        private DataGridViewRow? GetSelectedRow()
        {
            if (dataGridViewSaved.SelectedRows.Count == 0) return null;
            return dataGridViewSaved.SelectedRows[0];
        }

        private void CollapseLeftColumn()
        {
            if (tableLayout == null) return;
            tableLayout.SuspendLayout();
            tableLayout.ColumnStyles[0].SizeType = SizeType.Absolute;
            tableLayout.ColumnStyles[0].Width = 0;
            tableLayout.ColumnStyles[1].SizeType = SizeType.Percent;
            tableLayout.ColumnStyles[1].Width = 100;
            leftPanel.Visible = false;
            tableLayout.ResumeLayout();
        }

        private void RestoreLeftColumn()
        {
            if (tableLayout == null) return;
            tableLayout.SuspendLayout();
            tableLayout.ColumnStyles[0].SizeType = SizeType.Percent;
            tableLayout.ColumnStyles[0].Width = 50;
            tableLayout.ColumnStyles[1].SizeType = SizeType.Percent;
            tableLayout.ColumnStyles[1].Width = 50;
            leftPanel.Visible = true;
            tableLayout.ResumeLayout();
        }

        private void AddCredential(Credential cred)
        {
            credentials.Add(cred);
            string masked = MaskPassword(cred.Password);
            var idx = dataGridViewSaved.Rows.Add(cred.Platform, cred.Login, masked);
            var row = dataGridViewSaved.Rows[idx];
            row.Tag = cred;
            SaveCredentials();
        }

        private static string MaskPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;
            return new string('•', password.Length);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CollapseLeftColumn();

            if (form2 == null || form2.IsDisposed)
            {
                form2 = new generatepassword
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };
                form2.BackRequested += Form2_BackRequested;
                form2.CredentialSaved += Form2_CredentialSaved;

                foreach (Control ctl in rightPanel.Controls) ctl.Visible = false;

                rightPanel.Controls.Add(form2);
                form2.Show();
                form2.BringToFront();
            }
            else
            {
                foreach (Control ctl in rightPanel.Controls) ctl.Visible = false;

                if (!rightPanel.Controls.Contains(form2))
                    rightPanel.Controls.Add(form2);

                form2.Show();
                form2.BringToFront();
            }
        }

        private void Form2_CredentialSaved(object? sender, CredentialSavedEventArgs e)
        {
            var cred = new Credential
            {
                Platform = e.Platform,
                Login = e.Login,
                Password = e.Password
            };
            AddCredential(cred);
        }

        private void Form2_BackRequested(object? sender, EventArgs e)
        {
            if (form2 != null)
            {
                form2.BackRequested -= Form2_BackRequested;
                form2.CredentialSaved -= Form2_CredentialSaved;
                rightPanel.Controls.Remove(form2);
                form2.Dispose();
                form2 = null;
            }

            foreach (Control ctl in rightPanel.Controls) ctl.Visible = true;

            RestoreLeftColumn();
        }

        private void SaveCredentials()
        {
            try
            {
                var dir = Path.GetDirectoryName(DataFilePath);
                if (!Directory.Exists(dir!))
                    Directory.CreateDirectory(dir!);

                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(credentials, options);
                var plainBytes = Encoding.UTF8.GetBytes(json);

                var encrypted = ProtectedData.Protect(plainBytes, Entropy, DataProtectionScope.CurrentUser);

                File.WriteAllBytes(DataFilePath, encrypted);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Saving error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCredentials()
        {
            try
            {
                if (!File.Exists(DataFilePath)) return;

                var encrypted = File.ReadAllBytes(DataFilePath);
                var plainBytes = ProtectedData.Unprotect(encrypted, Entropy, DataProtectionScope.CurrentUser);
                var json = Encoding.UTF8.GetString(plainBytes);

                var loaded = JsonSerializer.Deserialize<List<Credential>>(json);
                if (loaded == null) return;

                credentials.Clear();
                dataGridViewSaved.Rows.Clear();

                credentials.AddRange(loaded);
                foreach (var c in credentials)
                {
                    var idx = dataGridViewSaved.Rows.Add(c.Platform, c.Login, MaskPassword(c.Password));
                    dataGridViewSaved.Rows[idx].Tag = c;
                }
            }
            catch (CryptographicException)
            {
                MessageBox.Show("Could not decrypt data file. File may have been created for another user or is corrupted..", "Decrypting file error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data reading error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

    
    }
}
