using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PassWorlManager
{
    public partial class generatepassword : Form
    {
        private Button buttonBack;
        private Button button1;
        private Button savepassword;
        private Button saveToFile;
        private Button saveEntry;
        private TextBox textBox1;

        private TrackBar trackBarLength;
        private Label labelLength;

        private TextBox textBoxLogin;
        private TextBox textBoxPlatform;
        private Label labelLogin;
        private Label labelPlatform;


        public event EventHandler? BackRequested;
        public event EventHandler<CredentialSavedEventArgs>? CredentialSaved;

        public generatepassword()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            buttonBack = new Button();
            button1 = new Button();
            savepassword = new Button();
            saveToFile = new Button();
            saveEntry = new Button();
            textBox1 = new TextBox();
            trackBarLength = new TrackBar();
            labelLength = new Label();
            textBoxLogin = new TextBox();
            textBoxPlatform = new TextBox();
            labelLogin = new Label();
            labelPlatform = new Label();
            ((System.ComponentModel.ISupportInitialize)trackBarLength).BeginInit();
            SuspendLayout();

            buttonBack.Location = new Point(12, 12);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(100, 30);
            buttonBack.TabIndex = 0;
            buttonBack.Text = "Back";
            buttonBack.Click += ButtonBack_Click;

            button1.Location = new Point(628, 12);
            button1.Name = "button1";
            button1.Size = new Size(160, 30);
            button1.TabIndex = 1;
            button1.Text = "Generate Password";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
 
            savepassword.Location = new Point(648, 48);
            savepassword.Name = "savepassword";
            savepassword.Size = new Size(140, 30);
            savepassword.TabIndex = 2;
            savepassword.Text = "Copy to Clipboard";
            savepassword.UseVisualStyleBackColor = true;
            savepassword.Click += savepassword_Click;

            saveToFile.Location = new Point(648, 84);
            saveToFile.Name = "saveToFile";
            saveToFile.Size = new Size(140, 30);
            saveToFile.TabIndex = 3;
            saveToFile.Text = "Save to file";
            saveToFile.UseVisualStyleBackColor = true;
            saveToFile.Click += saveToFile_Click;
 
            saveEntry.Location = new Point(648, 120);
            saveEntry.Name = "saveEntry";
            saveEntry.Size = new Size(140, 30);
            saveEntry.TabIndex = 4;
            saveEntry.Text = "Save";
            saveEntry.UseVisualStyleBackColor = true;
            saveEntry.Click += saveEntry_Click;
  
            textBox1.BackColor = SystemColors.ButtonHighlight;
            textBox1.Location = new Point(118, 220);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(540, 23);
            textBox1.TabIndex = 5;

            trackBarLength.AutoSize = false;
            trackBarLength.BackColor = SystemColors.ControlLightLight;
            trackBarLength.Location = new Point(196, 249);
            trackBarLength.Maximum = 100;
            trackBarLength.Minimum = 1;
            trackBarLength.Name = "trackBarLength";
            trackBarLength.Size = new Size(400, 45);
            trackBarLength.TabIndex = 6;
            trackBarLength.Value = 16;
            trackBarLength.Scroll += trackBarLength_Scroll;
            trackBarLength.ValueChanged += TrackBarLength_ValueChanged;
 
            labelLength.AutoSize = true;
            labelLength.Location = new Point(50, 223);
            labelLength.Name = "labelLength";
            labelLength.Size = new Size(62, 15);
            labelLength.TabIndex = 7;
            labelLength.Text = "Lenght: 16";

            textBoxLogin.Location = new Point(118, 191);
            textBoxLogin.Name = "textBoxLogin";
            textBoxLogin.Size = new Size(540, 23);
            textBoxLogin.TabIndex = 8;

            textBoxPlatform.Location = new Point(118, 162);
            textBoxPlatform.Name = "textBoxPlatform";
            textBoxPlatform.Size = new Size(540, 23);
            textBoxPlatform.TabIndex = 10;

            labelLogin.AutoSize = true;
            labelLogin.Location = new Point(72, 194);
            labelLogin.Name = "labelLogin";
            labelLogin.Size = new Size(40, 15);
            labelLogin.TabIndex = 9;
            labelLogin.Text = "Login:";

            labelPlatform.AutoSize = true;
            labelPlatform.Location = new Point(56, 165);
            labelPlatform.Name = "labelPlatform";
            labelPlatform.Size = new Size(56, 15);
            labelPlatform.TabIndex = 11;
            labelPlatform.Text = "platform:";

            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(800, 450);
            Controls.Add(trackBarLength);
            Controls.Add(labelLength);
            Controls.Add(textBox1);
            Controls.Add(textBoxLogin);
            Controls.Add(labelLogin);
            Controls.Add(textBoxPlatform);
            Controls.Add(labelPlatform);
            Controls.Add(saveEntry);
            Controls.Add(saveToFile);
            Controls.Add(savepassword);
            Controls.Add(button1);
            Controls.Add(buttonBack);
            Name = "generatepassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Password Generator";
            ((System.ComponentModel.ISupportInitialize)trackBarLength).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void TrackBarLength_ValueChanged(object? sender, EventArgs e)
        {
            labelLength.Text = $"Lenght: {trackBarLength.Value}";
        }

        private void ButtonBack_Click(object? sender, EventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int length = trackBarLength.Value;
            string password = GeneratePassword(length);
            textBox1.Text = password;
        }

        private void savepassword_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Generate password first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Clipboard.SetText(textBox1.Text);
                MessageBox.Show("Password coppied succesfully.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("U cannot copy this password: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void saveToFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("No password to save.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Save Password",
                Filter = "text (*.txt)|*.txt|All files (*.*)|*.*",
                FileName = "password.txt",
                DefaultExt = "txt",
                AddExtension = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                File.WriteAllText(sfd.FileName, textBox1.Text);
                MessageBox.Show("Password saved.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Saving Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void saveEntry_Click(object? sender, EventArgs e)
        {
            string platform = textBoxPlatform.Text.Trim();
            string login = textBoxLogin.Text.Trim();
            string password = textBox1.Text;

            if (string.IsNullOrEmpty(platform) || string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Chose platform and login.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Generate password first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            CredentialSaved?.Invoke(this, new CredentialSavedEventArgs(platform, login, password));
            MessageBox.Show("Saved.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            textBoxPlatform.Clear();
            textBoxLogin.Clear();
            textBox1.Clear();
        }

        private string GeneratePassword(int totalLength)
        {
            const string letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";
            const string symbols = "!@#$%^&*()-_=+[]{};:,.<>?";

            var rnd = Random.Shared;
            var chars = new List<char>(totalLength);

            for (int i = 0; i < totalLength; i++)
            {
                int pool = rnd.Next(3);
                switch (pool)
                {
                    case 0:
                        chars.Add(letters[rnd.Next(letters.Length)]);
                        break;
                    case 1:
                        chars.Add(digits[rnd.Next(digits.Length)]);
                        break;
                    default:
                        chars.Add(symbols[rnd.Next(symbols.Length)]);
                        break;
                }
            }

            for (int i = chars.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                char tmp = chars[i];
                chars[i] = chars[j];
                chars[j] = tmp;
            }

            return new string(chars.ToArray());
        }

        private void trackBarLength_Scroll(object sender, EventArgs e)
        {
        }
    }

    public sealed class CredentialSavedEventArgs : EventArgs
    {
        public string Platform { get; }
        public string Login { get; }
        public string Password { get; }

        public CredentialSavedEventArgs(string platform, string login, string password)
        {
            Platform = platform;
            Login = login;
            Password = password;
        }
    }
}