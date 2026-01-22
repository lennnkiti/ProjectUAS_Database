namespace ProjectUAS_Database
{
    partial class FormReport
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
            this.buttonKirim = new System.Windows.Forms.Button();
            this.buttonBatal = new System.Windows.Forms.Button();
            this.labelNamaDriver = new System.Windows.Forms.Label();
            this.labelMerkKendaraan = new System.Windows.Forms.Label();
            this.labelPlatNomor = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxLaporan = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonKirim
            // 
            this.buttonKirim.BackColor = System.Drawing.Color.Khaki;
            this.buttonKirim.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonKirim.Location = new System.Drawing.Point(267, 380);
            this.buttonKirim.Name = "buttonKirim";
            this.buttonKirim.Size = new System.Drawing.Size(100, 35);
            this.buttonKirim.TabIndex = 66;
            this.buttonKirim.Text = "Kirim";
            this.buttonKirim.UseVisualStyleBackColor = false;
            this.buttonKirim.Click += new System.EventHandler(this.buttonKirim_Click);
            // 
            // buttonBatal
            // 
            this.buttonBatal.BackColor = System.Drawing.Color.Khaki;
            this.buttonBatal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonBatal.Location = new System.Drawing.Point(27, 380);
            this.buttonBatal.Name = "buttonBatal";
            this.buttonBatal.Size = new System.Drawing.Size(100, 35);
            this.buttonBatal.TabIndex = 67;
            this.buttonBatal.Text = "Batal";
            this.buttonBatal.UseVisualStyleBackColor = false;
            this.buttonBatal.Click += new System.EventHandler(this.buttonBatal_Click);
            // 
            // labelNamaDriver
            // 
            this.labelNamaDriver.AutoSize = true;
            this.labelNamaDriver.BackColor = System.Drawing.Color.Beige;
            this.labelNamaDriver.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelNamaDriver.Location = new System.Drawing.Point(23, 24);
            this.labelNamaDriver.Name = "labelNamaDriver";
            this.labelNamaDriver.Size = new System.Drawing.Size(107, 21);
            this.labelNamaDriver.TabIndex = 66;
            this.labelNamaDriver.Text = "Nama Driver";
            // 
            // labelMerkKendaraan
            // 
            this.labelMerkKendaraan.AutoSize = true;
            this.labelMerkKendaraan.BackColor = System.Drawing.Color.Beige;
            this.labelMerkKendaraan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelMerkKendaraan.Location = new System.Drawing.Point(23, 106);
            this.labelMerkKendaraan.Name = "labelMerkKendaraan";
            this.labelMerkKendaraan.Size = new System.Drawing.Size(61, 21);
            this.labelMerkKendaraan.TabIndex = 69;
            this.labelMerkKendaraan.Text = "Report";
            // 
            // labelPlatNomor
            // 
            this.labelPlatNomor.AutoSize = true;
            this.labelPlatNomor.BackColor = System.Drawing.Color.Beige;
            this.labelPlatNomor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelPlatNomor.Location = new System.Drawing.Point(23, 63);
            this.labelPlatNomor.Name = "labelPlatNomor";
            this.labelPlatNomor.Size = new System.Drawing.Size(61, 21);
            this.labelPlatNomor.TabIndex = 70;
            this.labelPlatNomor.Text = "Report";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.Window;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(142, 214);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 32);
            this.label6.TabIndex = 71;
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Beige;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(23, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(305, 21);
            this.label2.TabIndex = 72;
            this.label2.Text = "Berikan laporan Anda mengenai Driver!";
            // 
            // textBoxLaporan
            // 
            this.textBoxLaporan.Location = new System.Drawing.Point(27, 50);
            this.textBoxLaporan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBoxLaporan.Multiline = true;
            this.textBoxLaporan.Name = "textBoxLaporan";
            this.textBoxLaporan.Size = new System.Drawing.Size(290, 49);
            this.textBoxLaporan.TabIndex = 73;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Beige;
            this.panel2.Controls.Add(this.labelNamaDriver);
            this.panel2.Controls.Add(this.labelMerkKendaraan);
            this.panel2.Controls.Add(this.labelPlatNomor);
            this.panel2.Location = new System.Drawing.Point(27, 81);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(340, 155);
            this.panel2.TabIndex = 75;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Beige;
            this.panel3.Controls.Add(this.textBoxLaporan);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Location = new System.Drawing.Point(27, 249);
            this.panel3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(340, 116);
            this.panel3.TabIndex = 76;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Khaki;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(27, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(340, 50);
            this.label3.TabIndex = 78;
            this.label3.Text = "REPORT";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(388, 434);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.buttonBatal);
            this.Controls.Add(this.buttonKirim);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Name = "FormReport";
            this.Text = "FormReport";
            this.Load += new System.EventHandler(this.FormReport_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button buttonKirim;
        private System.Windows.Forms.Button buttonBatal;
        private System.Windows.Forms.Label labelNamaDriver;
        private System.Windows.Forms.Label labelMerkKendaraan;
        private System.Windows.Forms.Label labelPlatNomor;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxLaporan;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
    }
}