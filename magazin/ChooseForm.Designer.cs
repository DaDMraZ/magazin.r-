namespace magazin
{
    partial class ChooseForm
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
            this.MonLabel = new System.Windows.Forms.Label();
            this.DopButton = new System.Windows.Forms.Button();
            this.MonsButton = new System.Windows.Forms.Button();
            this.InfoForm = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // MonLabel
            // 
            this.MonLabel.AutoSize = true;
            this.MonLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MonLabel.Location = new System.Drawing.Point(121, 30);
            this.MonLabel.Name = "MonLabel";
            this.MonLabel.Size = new System.Drawing.Size(350, 24);
            this.MonLabel.TabIndex = 0;
            this.MonLabel.Text = "Выберети Что Хотите Регестрироват";
            // 
            // DopButton
            // 
            this.DopButton.BackColor = System.Drawing.Color.MediumTurquoise;
            this.DopButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.DopButton.Location = new System.Drawing.Point(29, 112);
            this.DopButton.Name = "DopButton";
            this.DopButton.Size = new System.Drawing.Size(159, 72);
            this.DopButton.TabIndex = 1;
            this.DopButton.Text = "Редактирования Dop";
            this.DopButton.UseVisualStyleBackColor = false;
            this.DopButton.Click += new System.EventHandler(this.DopButton_Click);
            // 
            // MonsButton
            // 
            this.MonsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.MonsButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MonsButton.Location = new System.Drawing.Point(330, 153);
            this.MonsButton.Name = "MonsButton";
            this.MonsButton.Size = new System.Drawing.Size(179, 72);
            this.MonsButton.TabIndex = 2;
            this.MonsButton.Text = "Редактирования Mons";
            this.MonsButton.UseVisualStyleBackColor = false;
            this.MonsButton.Click += new System.EventHandler(this.MonsButton_Click);
            // 
            // InfoForm
            // 
            this.InfoForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.InfoForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.InfoForm.Location = new System.Drawing.Point(55, 282);
            this.InfoForm.Name = "InfoForm";
            this.InfoForm.Size = new System.Drawing.Size(186, 72);
            this.InfoForm.TabIndex = 3;
            this.InfoForm.Text = "Редактирования Users";
            this.InfoForm.UseVisualStyleBackColor = false;
            this.InfoForm.Click += new System.EventHandler(this.InfoForm_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(358, 228);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Основные Товары";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(81, 357);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Пользователи";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(26, 187);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(172, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "Дополнительные Товары";
            // 
            // ChooseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(553, 450);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.InfoForm);
            this.Controls.Add(this.MonsButton);
            this.Controls.Add(this.DopButton);
            this.Controls.Add(this.MonLabel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "ChooseForm";
            this.Text = "ChooseForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label MonLabel;
        private System.Windows.Forms.Button DopButton;
        private System.Windows.Forms.Button MonsButton;
        private System.Windows.Forms.Button InfoForm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}