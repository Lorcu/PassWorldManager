using System;
using System.Drawing;
using System.Windows.Forms;

namespace PassWorlManager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            buttonPassCreator = new Button();
            label1 = new Label();
            SuspendLayout();
            buttonPassCreator.Location = new Point(112, 12);
            buttonPassCreator.Name = "buttonPassCreator";
            buttonPassCreator.Size = new Size(174, 30);
            buttonPassCreator.TabIndex = 0;
            buttonPassCreator.Text = "Password Creator";
            buttonPassCreator.UseVisualStyleBackColor = true;
            buttonPassCreator.Click += button1_Click;

            label1.AutoSize = true;
            label1.Font = new Font("Lucida Sans Unicode", 9F, FontStyle.Italic, GraphicsUnit.Point, 238);
            label1.Location = new Point(277, 425);
            label1.Name = "label1";
            label1.Size = new Size(98, 16);
            label1.TabIndex = 1;
            label1.Text = "By Janusz Lorek";
            label1.Click += label1_Click;
   
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(buttonPassCreator);
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 238);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            Text = "PassWorldManager";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonPassCreator;
        private Label label1;
    }
}
