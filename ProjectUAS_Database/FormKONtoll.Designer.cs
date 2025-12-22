namespace ProjectUAS_Database
{
    partial class FormKONtoll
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
            this.textBoxHanKayak = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBoxHanKayak
            // 
            this.textBoxHanKayak.Location = new System.Drawing.Point(560, 63);
            this.textBoxHanKayak.Name = "textBoxHanKayak";
            this.textBoxHanKayak.Size = new System.Drawing.Size(100, 31);
            this.textBoxHanKayak.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(409, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "HAN KAYAK?";
            // 
            // FormKONtoll
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1385, 863);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxHanKayak);
            this.Name = "FormKONtoll";
            this.Text = "FormKONtol";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxHanKayak;
        private System.Windows.Forms.Label label1;
    }
}