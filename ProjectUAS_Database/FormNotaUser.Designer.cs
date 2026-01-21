namespace ProjectUAS_Database
{
    partial class FormNotaUser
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
            this.btnLihatDetail = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.labelNomorNota = new System.Windows.Forms.Label();
            this.labelTanggal = new System.Windows.Forms.Label();
            this.labelMethodPembayaran = new System.Windows.Forms.Label();
            this.labelTotalHarga = new System.Windows.Forms.Label();
            this.labelRating = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelJenisLayanan = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.buttonKeluar = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnLihatDetail
            // 
            this.btnLihatDetail.BackColor = System.Drawing.Color.Khaki;
            this.btnLihatDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnLihatDetail.ForeColor = System.Drawing.Color.Black;
            this.btnLihatDetail.Location = new System.Drawing.Point(41, 476);
            this.btnLihatDetail.Margin = new System.Windows.Forms.Padding(4);
            this.btnLihatDetail.Name = "btnLihatDetail";
            this.btnLihatDetail.Size = new System.Drawing.Size(211, 49);
            this.btnLihatDetail.TabIndex = 75;
            this.btnLihatDetail.Text = "LIHAT DETAIL";
            this.btnLihatDetail.UseVisualStyleBackColor = false;
            this.btnLihatDetail.Click += new System.EventHandler(this.btnLihatDetail_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Khaki;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(42, 29);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(712, 73);
            this.label3.TabIndex = 77;
            this.label3.Text = "DAFTAR NOTA JUAL";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelNomorNota
            // 
            this.labelNomorNota.AutoSize = true;
            this.labelNomorNota.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold);
            this.labelNomorNota.Location = new System.Drawing.Point(366, 23);
            this.labelNomorNota.Name = "labelNomorNota";
            this.labelNomorNota.Size = new System.Drawing.Size(207, 32);
            this.labelNomorNota.TabIndex = 78;
            this.labelNomorNota.Text = "Nilai Nomor Nota";
            // 
            // labelTanggal
            // 
            this.labelTanggal.AutoSize = true;
            this.labelTanggal.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold);
            this.labelTanggal.Location = new System.Drawing.Point(366, 69);
            this.labelTanggal.Name = "labelTanggal";
            this.labelTanggal.Size = new System.Drawing.Size(155, 32);
            this.labelTanggal.TabIndex = 79;
            this.labelTanggal.Text = "Nilai Tanggal";
            // 
            // labelMethodPembayaran
            // 
            this.labelMethodPembayaran.AutoSize = true;
            this.labelMethodPembayaran.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold);
            this.labelMethodPembayaran.Location = new System.Drawing.Point(366, 118);
            this.labelMethodPembayaran.Name = "labelMethodPembayaran";
            this.labelMethodPembayaran.Size = new System.Drawing.Size(297, 32);
            this.labelMethodPembayaran.TabIndex = 80;
            this.labelMethodPembayaran.Text = "Nilai Metode Pembayaran";
            // 
            // labelTotalHarga
            // 
            this.labelTotalHarga.AutoSize = true;
            this.labelTotalHarga.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold);
            this.labelTotalHarga.Location = new System.Drawing.Point(366, 169);
            this.labelTotalHarga.Name = "labelTotalHarga";
            this.labelTotalHarga.Size = new System.Drawing.Size(197, 32);
            this.labelTotalHarga.TabIndex = 81;
            this.labelTotalHarga.Text = "Nilai Total Harga";
            // 
            // labelRating
            // 
            this.labelRating.AutoSize = true;
            this.labelRating.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold);
            this.labelRating.Location = new System.Drawing.Point(366, 215);
            this.labelRating.Name = "labelRating";
            this.labelRating.Size = new System.Drawing.Size(141, 32);
            this.labelRating.TabIndex = 82;
            this.labelRating.Text = "Nilai Rating";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Beige;
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.labelJenisLayanan);
            this.panel1.Controls.Add(this.labelRating);
            this.panel1.Controls.Add(this.labelNomorNota);
            this.panel1.Controls.Add(this.labelTotalHarga);
            this.panel1.Controls.Add(this.labelTanggal);
            this.panel1.Controls.Add(this.labelMethodPembayaran);
            this.panel1.Location = new System.Drawing.Point(41, 127);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(713, 329);
            this.panel1.TabIndex = 83;
            // 
            // labelJenisLayanan
            // 
            this.labelJenisLayanan.AutoSize = true;
            this.labelJenisLayanan.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold);
            this.labelJenisLayanan.Location = new System.Drawing.Point(366, 264);
            this.labelJenisLayanan.Name = "labelJenisLayanan";
            this.labelJenisLayanan.Size = new System.Drawing.Size(221, 32);
            this.labelJenisLayanan.TabIndex = 83;
            this.labelJenisLayanan.Text = "Nilai Jenis Layanan";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 13.8F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(140, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 31);
            this.label1.TabIndex = 84;
            this.label1.Text = "Nomor Nota    :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Black", 13.8F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(192, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 31);
            this.label2.TabIndex = 85;
            this.label2.Text = "Tanggal    :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Black", 13.8F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(48, 119);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(281, 31);
            this.label4.TabIndex = 86;
            this.label4.Text = "Metode Pembayaran    :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Black", 13.8F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(149, 170);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(180, 31);
            this.label5.TabIndex = 87;
            this.label5.Text = "Total Harga    :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Black", 13.8F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(209, 216);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 31);
            this.label6.TabIndex = 88;
            this.label6.Text = "Rating    :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Black", 13.8F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(129, 265);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(200, 31);
            this.label7.TabIndex = 89;
            this.label7.Text = "Jenis Layanan    :";
            // 
            // buttonKeluar
            // 
            this.buttonKeluar.BackColor = System.Drawing.Color.Khaki;
            this.buttonKeluar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonKeluar.ForeColor = System.Drawing.Color.Black;
            this.buttonKeluar.Location = new System.Drawing.Point(597, 476);
            this.buttonKeluar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonKeluar.Name = "buttonKeluar";
            this.buttonKeluar.Size = new System.Drawing.Size(157, 49);
            this.buttonKeluar.TabIndex = 84;
            this.buttonKeluar.Text = "&KELUAR";
            this.buttonKeluar.UseVisualStyleBackColor = false;
            // 
            // FormNotaUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(813, 566);
            this.Controls.Add(this.buttonKeluar);
            this.Controls.Add(this.btnLihatDetail);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Name = "FormNotaUser";
            this.Text = "FormNotaUser";
            this.Load += new System.EventHandler(this.FormNotaUser_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnLihatDetail;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelNomorNota;
        private System.Windows.Forms.Label labelTanggal;
        private System.Windows.Forms.Label labelMethodPembayaran;
        private System.Windows.Forms.Label labelTotalHarga;
        private System.Windows.Forms.Label labelRating;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelJenisLayanan;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonKeluar;
    }
}