namespace magazin
{
    partial class RegForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Логин = new System.Windows.Forms.Label();
            this.LoginTextBox = new System.Windows.Forms.TextBox();
            this.FamTextBox = new System.Windows.Forms.TextBox();
            this.Фамилия = new System.Windows.Forms.Label();
            this.ParolTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.NameTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.PovParolTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.RegButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Логин
            // 
            this.Логин.AutoSize = true;
            this.Логин.Cursor = System.Windows.Forms.Cursors.Default;
            this.Логин.Location = new System.Drawing.Point(13, 118);
            this.Логин.Name = "Логин";
            this.Логин.Size = new System.Drawing.Size(38, 13);
            this.Логин.TabIndex = 0;
            this.Логин.Text = "Логин";
            // 
            // LoginTextBox
            // 
            this.LoginTextBox.BackColor = System.Drawing.SystemColors.HighlightText;
            this.LoginTextBox.Location = new System.Drawing.Point(12, 134);
            this.LoginTextBox.Name = "LoginTextBox";
            this.LoginTextBox.Size = new System.Drawing.Size(245, 20);
            this.LoginTextBox.TabIndex = 1;
            // 
            // FamTextBox
            // 
            this.FamTextBox.BackColor = System.Drawing.SystemColors.HighlightText;
            this.FamTextBox.Location = new System.Drawing.Point(12, 82);
            this.FamTextBox.Name = "FamTextBox";
            this.FamTextBox.Size = new System.Drawing.Size(245, 20);
            this.FamTextBox.TabIndex = 3;
            // 
            // Фамилия
            // 
            this.Фамилия.AutoSize = true;
            this.Фамилия.Cursor = System.Windows.Forms.Cursors.Default;
            this.Фамилия.Location = new System.Drawing.Point(13, 66);
            this.Фамилия.Name = "Фамилия";
            this.Фамилия.Size = new System.Drawing.Size(56, 13);
            this.Фамилия.TabIndex = 2;
            this.Фамилия.Text = "Фамилия";
            // 
            // ParolTextBox
            // 
            this.ParolTextBox.BackColor = System.Drawing.SystemColors.HighlightText;
            this.ParolTextBox.Location = new System.Drawing.Point(16, 205);
            this.ParolTextBox.Name = "ParolTextBox";
            this.ParolTextBox.PasswordChar = '*';
            this.ParolTextBox.Size = new System.Drawing.Size(245, 20);
            this.ParolTextBox.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.label2.Location = new System.Drawing.Point(13, 189);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Пароль";
            // 
            // NameTextBox
            // 
            this.NameTextBox.BackColor = System.Drawing.SystemColors.HighlightText;
            this.NameTextBox.Location = new System.Drawing.Point(12, 32);
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.Size = new System.Drawing.Size(245, 20);
            this.NameTextBox.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.label1.Location = new System.Drawing.Point(13, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Имя";
            // 
            // PovParolTextBox
            // 
            this.PovParolTextBox.BackColor = System.Drawing.SystemColors.HighlightText;
            this.PovParolTextBox.Location = new System.Drawing.Point(12, 260);
            this.PovParolTextBox.Name = "PovParolTextBox";
            this.PovParolTextBox.PasswordChar = '*';
            this.PovParolTextBox.Size = new System.Drawing.Size(245, 20);
            this.PovParolTextBox.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Cursor = System.Windows.Forms.Cursors.Default;
            this.label3.Location = new System.Drawing.Point(13, 244);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Повторите Пароль";
            // 
            // RegButton
            // 
            this.RegButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.RegButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.RegButton.Location = new System.Drawing.Point(0, 332);
            this.RegButton.Name = "RegButton";
            this.RegButton.Size = new System.Drawing.Size(277, 118);
            this.RegButton.TabIndex = 10;
            this.RegButton.Text = "Зарегестривоватся";
            this.RegButton.UseVisualStyleBackColor = true;
            this.RegButton.Click += new System.EventHandler(this.RegButton_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label4.Font = new System.Drawing.Font("Alef", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(9, 301);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(267, 18);
            this.label4.TabIndex = 11;
            this.label4.Text = "*Все поля обязательно к заполнению*";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // RegForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.ClientSize = new System.Drawing.Size(277, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.RegButton);
            this.Controls.Add(this.PovParolTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.NameTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ParolTextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.FamTextBox);
            this.Controls.Add(this.Фамилия);
            this.Controls.Add(this.LoginTextBox);
            this.Controls.Add(this.Логин);
            this.Name = "RegForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Логин;
        private System.Windows.Forms.TextBox LoginTextBox;
        private System.Windows.Forms.TextBox FamTextBox;
        private System.Windows.Forms.Label Фамилия;
        private System.Windows.Forms.TextBox ParolTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox NameTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox PovParolTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button RegButton;
        private System.Windows.Forms.Label label4;
    }
}