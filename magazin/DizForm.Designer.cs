namespace magazin
{
    partial class DizForm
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.Labelbutton = new System.Windows.Forms.Button();
            this.PrimerLabel = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.PrimerPanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.PanelButton = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.PrimerTextBox = new System.Windows.Forms.TextBox();
            this.TextBoxButton = new System.Windows.Forms.Button();
            this.LabelfontDialog = new System.Windows.Forms.FontDialog();
            this.colorDialogPanel = new System.Windows.Forms.ColorDialog();
            this.TextBoxfontDialog = new System.Windows.Forms.FontDialog();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.ButtonButton = new System.Windows.Forms.Button();
            this.PrimerButton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.ButtonfontDialog = new System.Windows.Forms.FontDialog();
            this.button1 = new System.Windows.Forms.Button();
            this.ButtonColorBackDialog = new System.Windows.Forms.ColorDialog();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(421, 225);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tabPage1.Controls.Add(this.Labelbutton);
            this.tabPage1.Controls.Add(this.PrimerLabel);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(413, 199);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "label";
            // 
            // Labelbutton
            // 
            this.Labelbutton.Location = new System.Drawing.Point(29, 29);
            this.Labelbutton.Name = "Labelbutton";
            this.Labelbutton.Size = new System.Drawing.Size(129, 60);
            this.Labelbutton.TabIndex = 1;
            this.Labelbutton.Text = "Изменить";
            this.Labelbutton.UseVisualStyleBackColor = true;
            this.Labelbutton.Click += new System.EventHandler(this.Labelbutton_Click);
            // 
            // PrimerLabel
            // 
            this.PrimerLabel.AutoSize = true;
            this.PrimerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PrimerLabel.Location = new System.Drawing.Point(204, 29);
            this.PrimerLabel.Name = "PrimerLabel";
            this.PrimerLabel.Size = new System.Drawing.Size(166, 120);
            this.PrimerLabel.TabIndex = 0;
            this.PrimerLabel.Text = "Пример надписи:\r\nАаБбВвГгДдЕе\r\nAaBcCcDdEeFf\r\n1234567890\r\n. , / * - _ = + \r\n";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tabPage2.Controls.Add(this.PrimerPanel);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.PanelButton);
            this.tabPage2.ForeColor = System.Drawing.Color.Black;
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(413, 199);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "panel";
            // 
            // PrimerPanel
            // 
            this.PrimerPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PrimerPanel.Location = new System.Drawing.Point(155, 45);
            this.PrimerPanel.Name = "PrimerPanel";
            this.PrimerPanel.Size = new System.Drawing.Size(246, 153);
            this.PrimerPanel.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(220, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Пример Панели";
            // 
            // PanelButton
            // 
            this.PanelButton.Location = new System.Drawing.Point(19, 26);
            this.PanelButton.Name = "PanelButton";
            this.PanelButton.Size = new System.Drawing.Size(116, 47);
            this.PanelButton.TabIndex = 0;
            this.PanelButton.Text = "Изменить";
            this.PanelButton.UseVisualStyleBackColor = true;
            this.PanelButton.Click += new System.EventHandler(this.PanelButton_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.LightCyan;
            this.tabPage3.Controls.Add(this.PrimerTextBox);
            this.tabPage3.Controls.Add(this.TextBoxButton);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(413, 199);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "TextBox";
            // 
            // PrimerTextBox
            // 
            this.PrimerTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PrimerTextBox.Location = new System.Drawing.Point(217, 23);
            this.PrimerTextBox.Multiline = true;
            this.PrimerTextBox.Name = "PrimerTextBox";
            this.PrimerTextBox.Size = new System.Drawing.Size(150, 135);
            this.PrimerTextBox.TabIndex = 1;
            this.PrimerTextBox.Text = "Пример надписи:\r\nАаБбВвГгДдЕе\r\nAaBcCcDdEeFf\r\n1234567890\r\n. , / * - _ = + \r\n";
            // 
            // TextBoxButton
            // 
            this.TextBoxButton.Location = new System.Drawing.Point(33, 23);
            this.TextBoxButton.Name = "TextBoxButton";
            this.TextBoxButton.Size = new System.Drawing.Size(123, 50);
            this.TextBoxButton.TabIndex = 0;
            this.TextBoxButton.Text = "Изменить";
            this.TextBoxButton.UseVisualStyleBackColor = true;
            this.TextBoxButton.Click += new System.EventHandler(this.TextBoxButton_Click);
            // 
            // LabelfontDialog
            // 
            this.LabelfontDialog.ShowColor = true;
            // 
            // TextBoxfontDialog
            // 
            this.TextBoxfontDialog.ShowColor = true;
            // 
            // tabPage4
            // 
            this.tabPage4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tabPage4.Controls.Add(this.button1);
            this.tabPage4.Controls.Add(this.label2);
            this.tabPage4.Controls.Add(this.PrimerButton);
            this.tabPage4.Controls.Add(this.ButtonButton);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(413, 199);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Button";
            // 
            // ButtonButton
            // 
            this.ButtonButton.Location = new System.Drawing.Point(28, 26);
            this.ButtonButton.Name = "ButtonButton";
            this.ButtonButton.Size = new System.Drawing.Size(139, 48);
            this.ButtonButton.TabIndex = 0;
            this.ButtonButton.Text = "Изменить Шрифт";
            this.ButtonButton.UseVisualStyleBackColor = true;
            this.ButtonButton.Click += new System.EventHandler(this.ButtonButton_Click);
            // 
            // PrimerButton
            // 
            this.PrimerButton.Location = new System.Drawing.Point(210, 67);
            this.PrimerButton.Name = "PrimerButton";
            this.PrimerButton.Size = new System.Drawing.Size(139, 67);
            this.PrimerButton.TabIndex = 1;
            this.PrimerButton.Text = "button2";
            this.PrimerButton.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(217, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Пример Кнопки:";
            // 
            // ButtonfontDialog
            // 
            this.ButtonfontDialog.ShowColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(28, 115);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(139, 48);
            this.button1.TabIndex = 3;
            this.button1.Text = "Изменить Цвет";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // DizForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(421, 225);
            this.Controls.Add(this.tabControl1);
            this.Name = "DizForm";
            this.Text = "DizForm";
            this.Load += new System.EventHandler(this.DizForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button Labelbutton;
        private System.Windows.Forms.Label PrimerLabel;
        private System.Windows.Forms.FontDialog LabelfontDialog;
        private System.Windows.Forms.Button PanelButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel PrimerPanel;
        private System.Windows.Forms.ColorDialog colorDialogPanel;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TextBox PrimerTextBox;
        private System.Windows.Forms.Button TextBoxButton;
        private System.Windows.Forms.FontDialog TextBoxfontDialog;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button PrimerButton;
        private System.Windows.Forms.Button ButtonButton;
        private System.Windows.Forms.FontDialog ButtonfontDialog;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ColorDialog ButtonColorBackDialog;
    }
}