namespace magazin
{
    partial class AdminForm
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
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.DeletePanel = new System.Windows.Forms.Panel();
            this.HelpDelButton = new System.Windows.Forms.Button();
            this.DelLabel = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.DelButton = new System.Windows.Forms.Button();
            this.DelComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.AddPanel = new System.Windows.Forms.Panel();
            this.HelpAddButton = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.NameTextBox = new System.Windows.Forms.TextBox();
            this.LevelTextBox = new System.Windows.Forms.TextBox();
            this.TipComboBox = new System.Windows.Forms.ComboBox();
            this.RarityComboBox = new System.Windows.Forms.ComboBox();
            this.AddButton = new System.Windows.Forms.Button();
            this.OpicTextBox = new System.Windows.Forms.TextBox();
            this.LoadPictureBox = new System.Windows.Forms.PictureBox();
            this.LoadPicButton = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.DamageTextBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.DeletePanel.SuspendLayout();
            this.AddPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LoadPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Location = new System.Drawing.Point(679, 316);
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.Size = new System.Drawing.Size(120, 80);
            this.checkedListBox1.TabIndex = 0;
            // 
            // DeletePanel
            // 
            this.DeletePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.DeletePanel.Controls.Add(this.HelpDelButton);
            this.DeletePanel.Controls.Add(this.DelLabel);
            this.DeletePanel.Controls.Add(this.label9);
            this.DeletePanel.Controls.Add(this.label10);
            this.DeletePanel.Controls.Add(this.DelButton);
            this.DeletePanel.Controls.Add(this.DelComboBox);
            this.DeletePanel.Controls.Add(this.label1);
            this.DeletePanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.DeletePanel.Location = new System.Drawing.Point(0, 0);
            this.DeletePanel.Name = "DeletePanel";
            this.DeletePanel.Size = new System.Drawing.Size(848, 124);
            this.DeletePanel.TabIndex = 1;
            this.DeletePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.DeletePanel_Paint);
            // 
            // HelpDelButton
            // 
            this.HelpDelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HelpDelButton.Location = new System.Drawing.Point(605, 63);
            this.HelpDelButton.Name = "HelpDelButton";
            this.HelpDelButton.Size = new System.Drawing.Size(53, 43);
            this.HelpDelButton.TabIndex = 21;
            this.HelpDelButton.Text = "?";
            this.HelpDelButton.UseVisualStyleBackColor = true;
            // 
            // DelLabel
            // 
            this.DelLabel.AutoSize = true;
            this.DelLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DelLabel.ForeColor = System.Drawing.Color.Red;
            this.DelLabel.Location = new System.Drawing.Point(500, 70);
            this.DelLabel.Name = "DelLabel";
            this.DelLabel.Size = new System.Drawing.Size(37, 25);
            this.DelLabel.TabIndex = 7;
            this.DelLabel.Text = "ок";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(177, 22);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(240, 18);
            this.label9.TabIndex = 5;
            this.label9.Text = "Выюерети Обьект Для Удаления";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(203, 75);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(198, 18);
            this.label10.TabIndex = 4;
            this.label10.Text = "Для удаления вы выбрали:";
            // 
            // DelButton
            // 
            this.DelButton.Location = new System.Drawing.Point(680, 63);
            this.DelButton.Name = "DelButton";
            this.DelButton.Size = new System.Drawing.Size(145, 43);
            this.DelButton.TabIndex = 3;
            this.DelButton.Text = "Удалить";
            this.DelButton.UseVisualStyleBackColor = true;
            this.DelButton.Click += new System.EventHandler(this.DelButton_Click);
            // 
            // DelComboBox
            // 
            this.DelComboBox.FormattingEnabled = true;
            this.DelComboBox.Location = new System.Drawing.Point(437, 19);
            this.DelComboBox.Name = "DelComboBox";
            this.DelComboBox.Size = new System.Drawing.Size(175, 26);
            this.DelComboBox.TabIndex = 1;
            this.DelComboBox.SelectedIndexChanged += new System.EventHandler(this.DelComboBox_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Удалить Обьект";
            // 
            // AddPanel
            // 
            this.AddPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.AddPanel.Controls.Add(this.HelpAddButton);
            this.AddPanel.Controls.Add(this.label8);
            this.AddPanel.Controls.Add(this.NameTextBox);
            this.AddPanel.Controls.Add(this.LevelTextBox);
            this.AddPanel.Controls.Add(this.TipComboBox);
            this.AddPanel.Controls.Add(this.RarityComboBox);
            this.AddPanel.Controls.Add(this.AddButton);
            this.AddPanel.Controls.Add(this.OpicTextBox);
            this.AddPanel.Controls.Add(this.LoadPictureBox);
            this.AddPanel.Controls.Add(this.LoadPicButton);
            this.AddPanel.Controls.Add(this.label7);
            this.AddPanel.Controls.Add(this.label6);
            this.AddPanel.Controls.Add(this.DamageTextBox);
            this.AddPanel.Controls.Add(this.label5);
            this.AddPanel.Controls.Add(this.label2);
            this.AddPanel.Controls.Add(this.label4);
            this.AddPanel.Controls.Add(this.label3);
            this.AddPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AddPanel.ForeColor = System.Drawing.Color.Black;
            this.AddPanel.Location = new System.Drawing.Point(0, 124);
            this.AddPanel.Name = "AddPanel";
            this.AddPanel.Size = new System.Drawing.Size(848, 317);
            this.AddPanel.TabIndex = 2;
            // 
            // HelpAddButton
            // 
            this.HelpAddButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HelpAddButton.Location = new System.Drawing.Point(525, 254);
            this.HelpAddButton.Name = "HelpAddButton";
            this.HelpAddButton.Size = new System.Drawing.Size(53, 51);
            this.HelpAddButton.TabIndex = 20;
            this.HelpAddButton.Text = "?";
            this.HelpAddButton.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(4, 44);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 18);
            this.label8.TabIndex = 19;
            this.label8.Text = "Названия";
            // 
            // NameTextBox
            // 
            this.NameTextBox.Location = new System.Drawing.Point(79, 41);
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.Size = new System.Drawing.Size(143, 24);
            this.NameTextBox.TabIndex = 18;
            // 
            // LevelTextBox
            // 
            this.LevelTextBox.Location = new System.Drawing.Point(79, 92);
            this.LevelTextBox.Name = "LevelTextBox";
            this.LevelTextBox.Size = new System.Drawing.Size(143, 24);
            this.LevelTextBox.TabIndex = 17;
            // 
            // TipComboBox
            // 
            this.TipComboBox.FormattingEnabled = true;
            this.TipComboBox.Items.AddRange(new object[] {
            "Меч",
            "Посох",
            "Булава",
            "Заклинания",
            "Зелье",
            "Коса"});
            this.TipComboBox.Location = new System.Drawing.Point(79, 190);
            this.TipComboBox.Name = "TipComboBox";
            this.TipComboBox.Size = new System.Drawing.Size(143, 26);
            this.TipComboBox.TabIndex = 16;
            // 
            // RarityComboBox
            // 
            this.RarityComboBox.FormattingEnabled = true;
            this.RarityComboBox.Items.AddRange(new object[] {
            "Муссор",
            "Обычная",
            "Редкая",
            "Легендарная",
            "Мифическая",
            "Секретное"});
            this.RarityComboBox.Location = new System.Drawing.Point(79, 142);
            this.RarityComboBox.Name = "RarityComboBox";
            this.RarityComboBox.Size = new System.Drawing.Size(143, 26);
            this.RarityComboBox.TabIndex = 15;
            this.RarityComboBox.SelectedIndexChanged += new System.EventHandler(this.RaretyComboBox_SelectedIndexChanged);
            // 
            // AddButton
            // 
            this.AddButton.ForeColor = System.Drawing.Color.Black;
            this.AddButton.Location = new System.Drawing.Point(584, 254);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(252, 52);
            this.AddButton.TabIndex = 13;
            this.AddButton.Text = "Довавить Товар";
            this.AddButton.UseVisualStyleBackColor = true;
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // OpicTextBox
            // 
            this.OpicTextBox.Location = new System.Drawing.Point(605, 19);
            this.OpicTextBox.Multiline = true;
            this.OpicTextBox.Name = "OpicTextBox";
            this.OpicTextBox.Size = new System.Drawing.Size(220, 210);
            this.OpicTextBox.TabIndex = 12;
            // 
            // LoadPictureBox
            // 
            this.LoadPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LoadPictureBox.Location = new System.Drawing.Point(333, 19);
            this.LoadPictureBox.Name = "LoadPictureBox";
            this.LoadPictureBox.Size = new System.Drawing.Size(249, 178);
            this.LoadPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LoadPictureBox.TabIndex = 11;
            this.LoadPictureBox.TabStop = false;
            // 
            // LoadPicButton
            // 
            this.LoadPicButton.ForeColor = System.Drawing.Color.Black;
            this.LoadPicButton.Location = new System.Drawing.Point(333, 192);
            this.LoadPicButton.Name = "LoadPicButton";
            this.LoadPicButton.Size = new System.Drawing.Size(252, 37);
            this.LoadPicButton.TabIndex = 10;
            this.LoadPicButton.Text = "Загрузить Картинку";
            this.LoadPicButton.UseVisualStyleBackColor = true;
            this.LoadPicButton.Click += new System.EventHandler(this.LoadPicButton_Click_1);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(-3, 288);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(320, 18);
            this.label7.TabIndex = 9;
            this.label7.Text = "*Поля Обязательные Для Заполнения*";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 248);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 18);
            this.label6.TabIndex = 8;
            this.label6.Text = "Дамаг";
            // 
            // DamageTextBox
            // 
            this.DamageTextBox.Location = new System.Drawing.Point(79, 242);
            this.DamageTextBox.Name = "DamageTextBox";
            this.DamageTextBox.Size = new System.Drawing.Size(143, 24);
            this.DamageTextBox.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(31, 198);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(33, 18);
            this.label5.TabIndex = 6;
            this.label5.Text = "Тип";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "Добавить Обьект";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 18);
            this.label4.TabIndex = 5;
            this.label4.Text = "Редкость";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 18);
            this.label3.TabIndex = 4;
            this.label3.Text = "Уровень";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(848, 441);
            this.Controls.Add(this.AddPanel);
            this.Controls.Add(this.DeletePanel);
            this.Controls.Add(this.checkedListBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            this.DeletePanel.ResumeLayout(false);
            this.DeletePanel.PerformLayout();
            this.AddPanel.ResumeLayout(false);
            this.AddPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LoadPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.CheckedListBox checkedListBox1;
        private System.Windows.Forms.Panel DeletePanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel AddPanel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox LoadPictureBox;
        private System.Windows.Forms.Button LoadPicButton;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox DamageTextBox;
        private System.Windows.Forms.Button AddButton;
        private System.Windows.Forms.TextBox OpicTextBox;
        private System.Windows.Forms.ComboBox TipComboBox;
        private System.Windows.Forms.ComboBox RarityComboBox;
        private System.Windows.Forms.TextBox LevelTextBox;
        private System.Windows.Forms.TextBox NameTextBox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ComboBox DelComboBox;
        private System.Windows.Forms.Button DelButton;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label DelLabel;
        private System.Windows.Forms.Button HelpDelButton;
        private System.Windows.Forms.Button HelpAddButton;
    }
}