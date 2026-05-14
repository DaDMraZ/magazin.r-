namespace magazin
{
    partial class DopiForm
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
            this.DopLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // DopLabel
            // 
            this.DopLabel.AutoSize = true;
            this.DopLabel.Location = new System.Drawing.Point(37, 66);
            this.DopLabel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.DopLabel.Name = "DopLabel";
            this.DopLabel.Size = new System.Drawing.Size(60, 24);
            this.DopLabel.TabIndex = 0;
            this.DopLabel.Text = "label1";
            // 
            // DopiForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(728, 463);
            this.Controls.Add(this.DopLabel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "DopiForm";
            this.Text = "DopiForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label DopLabel;
    }
}