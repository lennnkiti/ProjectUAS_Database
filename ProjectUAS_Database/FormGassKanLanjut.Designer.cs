namespace ProjectUAS_Database
{
    partial class FormGassKanLanjut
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
            this.comboBoxTitikTujuan = new System.Windows.Forms.ComboBox();
            this.buttonKembali = new System.Windows.Forms.Button();
            this.buttonLanjut = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.dateTimePickerJamJemput = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBoxTitikTujuan
            // 
            this.comboBoxTitikTujuan.FormattingEnabled = true;
            this.comboBoxTitikTujuan.Location = new System.Drawing.Point(195, 76);
            this.comboBoxTitikTujuan.Name = "comboBoxTitikTujuan";
            this.comboBoxTitikTujuan.Size = new System.Drawing.Size(277, 24);
            this.comboBoxTitikTujuan.TabIndex = 37;
            // 
            // buttonKembali
            // 
            this.buttonKembali.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonKembali.Location = new System.Drawing.Point(35, 315);
            this.buttonKembali.Margin = new System.Windows.Forms.Padding(4);
            this.buttonKembali.Name = "buttonKembali";
            this.buttonKembali.Size = new System.Drawing.Size(133, 43);
            this.buttonKembali.TabIndex = 36;
            this.buttonKembali.Text = "Kembali";
            this.buttonKembali.UseVisualStyleBackColor = true;
            // 
            // buttonLanjut
            // 
            this.buttonLanjut.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLanjut.Location = new System.Drawing.Point(340, 315);
            this.buttonLanjut.Margin = new System.Windows.Forms.Padding(4);
            this.buttonLanjut.Name = "buttonLanjut";
            this.buttonLanjut.Size = new System.Drawing.Size(133, 43);
            this.buttonLanjut.TabIndex = 35;
            this.buttonLanjut.Text = "Lanjut";
            this.buttonLanjut.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.panel2.Controls.Add(this.comboBoxTitikTujuan);
            this.panel2.Controls.Add(this.buttonKembali);
            this.panel2.Controls.Add(this.buttonLanjut);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.dateTimePickerJamJemput);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Location = new System.Drawing.Point(0, 2);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(703, 398);
            this.panel2.TabIndex = 37;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(29, 76);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 28);
            this.label2.TabIndex = 23;
            this.label2.Text = "Titik Antar";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(29, 122);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(122, 28);
            this.label8.TabIndex = 26;
            this.label8.Text = "Jam Jemput";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(163, 76);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(17, 28);
            this.label10.TabIndex = 30;
            this.label10.Text = ":";
            // 
            // dateTimePickerJamJemput
            // 
            this.dateTimePickerJamJemput.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dateTimePickerJamJemput.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerJamJemput.Location = new System.Drawing.Point(195, 123);
            this.dateTimePickerJamJemput.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePickerJamJemput.Name = "dateTimePickerJamJemput";
            this.dateTimePickerJamJemput.ShowUpDown = true;
            this.dateTimePickerJamJemput.Size = new System.Drawing.Size(277, 22);
            this.dateTimePickerJamJemput.TabIndex = 28;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(163, 122);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(17, 28);
            this.label9.TabIndex = 29;
            this.label9.Text = ":";
            // 
            // FormGassKanLanjut
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(921, 568);
            this.Controls.Add(this.panel2);
            this.Name = "FormGassKanLanjut";
            this.Text = "FormGassKanLanjut";
            this.Load += new System.EventHandler(this.FormGassKanLanjut_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox comboBoxTitikTujuan;
        private System.Windows.Forms.Button buttonKembali;
        private System.Windows.Forms.Button buttonLanjut;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker dateTimePickerJamJemput;
        private System.Windows.Forms.Label label9;
    }
}