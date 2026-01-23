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
            this.label3 = new System.Windows.Forms.Label();
            this.labelNomorNota = new System.Windows.Forms.Label();
            this.labelTanggal = new System.Windows.Forms.Label();
            this.labelMethodPembayaran = new System.Windows.Forms.Label();
            this.labelTotalHarga = new System.Windows.Forms.Label();
            this.labelRating = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelBiayaPermintaanDW = new System.Windows.Forms.Label();
            this.labelNilaiDW = new System.Windows.Forms.Label();
            this.labelNilaiMB = new System.Windows.Forms.Label();
            this.labelPermintaanMB = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.labelJenisLayanan = new System.Windows.Forms.Label();
            this.buttonKeluar = new System.Windows.Forms.Button();
            this.dataGridViewNota = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNota)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Khaki;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(41, 33);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(746, 73);
            this.label3.TabIndex = 77;
            this.label3.Text = "NOTA";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelNomorNota
            // 
            this.labelNomorNota.AutoSize = true;
            this.labelNomorNota.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelNomorNota.Location = new System.Drawing.Point(396, 27);
            this.labelNomorNota.Name = "labelNomorNota";
            this.labelNomorNota.Size = new System.Drawing.Size(172, 28);
            this.labelNomorNota.TabIndex = 78;
            this.labelNomorNota.Text = "Nilai Nomor Nota";
            // 
            // labelTanggal
            // 
            this.labelTanggal.AutoSize = true;
            this.labelTanggal.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelTanggal.Location = new System.Drawing.Point(396, 64);
            this.labelTanggal.Name = "labelTanggal";
            this.labelTanggal.Size = new System.Drawing.Size(128, 28);
            this.labelTanggal.TabIndex = 79;
            this.labelTanggal.Text = "Nilai Tanggal";
            // 
            // labelMethodPembayaran
            // 
            this.labelMethodPembayaran.AutoSize = true;
            this.labelMethodPembayaran.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelMethodPembayaran.Location = new System.Drawing.Point(396, 103);
            this.labelMethodPembayaran.Name = "labelMethodPembayaran";
            this.labelMethodPembayaran.Size = new System.Drawing.Size(246, 28);
            this.labelMethodPembayaran.TabIndex = 80;
            this.labelMethodPembayaran.Text = "Nilai Metode Pembayaran";
            // 
            // labelTotalHarga
            // 
            this.labelTotalHarga.AutoSize = true;
            this.labelTotalHarga.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelTotalHarga.Location = new System.Drawing.Point(396, 142);
            this.labelTotalHarga.Name = "labelTotalHarga";
            this.labelTotalHarga.Size = new System.Drawing.Size(161, 28);
            this.labelTotalHarga.TabIndex = 81;
            this.labelTotalHarga.Text = "Nilai Total Harga";
            // 
            // labelRating
            // 
            this.labelRating.AutoSize = true;
            this.labelRating.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelRating.Location = new System.Drawing.Point(396, 180);
            this.labelRating.Name = "labelRating";
            this.labelRating.Size = new System.Drawing.Size(116, 28);
            this.labelRating.TabIndex = 82;
            this.labelRating.Text = "Nilai Rating";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Beige;
            this.panel1.Controls.Add(this.labelBiayaPermintaanDW);
            this.panel1.Controls.Add(this.labelNilaiDW);
            this.panel1.Controls.Add(this.labelNilaiMB);
            this.panel1.Controls.Add(this.labelPermintaanMB);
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
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(746, 361);
            this.panel1.TabIndex = 83;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // labelBiayaPermintaanDW
            // 
            this.labelBiayaPermintaanDW.AutoSize = true;
            this.labelBiayaPermintaanDW.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelBiayaPermintaanDW.Location = new System.Drawing.Point(35, 296);
            this.labelBiayaPermintaanDW.Name = "labelBiayaPermintaanDW";
            this.labelBiayaPermintaanDW.Size = new System.Drawing.Size(345, 28);
            this.labelBiayaPermintaanDW.TabIndex = 93;
            this.labelBiayaPermintaanDW.Text = "Biaya Permintaan Driver Wanita    :";
            // 
            // labelNilaiDW
            // 
            this.labelNilaiDW.AutoSize = true;
            this.labelNilaiDW.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelNilaiDW.Location = new System.Drawing.Point(396, 296);
            this.labelNilaiDW.Name = "labelNilaiDW";
            this.labelNilaiDW.Size = new System.Drawing.Size(93, 28);
            this.labelNilaiDW.TabIndex = 92;
            this.labelNilaiDW.Text = "Rp. 1.500";
            // 
            // labelNilaiMB
            // 
            this.labelNilaiMB.AutoSize = true;
            this.labelNilaiMB.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelNilaiMB.Location = new System.Drawing.Point(396, 256);
            this.labelNilaiMB.Name = "labelNilaiMB";
            this.labelNilaiMB.Size = new System.Drawing.Size(96, 28);
            this.labelNilaiMB.TabIndex = 91;
            this.labelNilaiMB.Text = "Rp. 5.000";
            // 
            // labelPermintaanMB
            // 
            this.labelPermintaanMB.AutoSize = true;
            this.labelPermintaanMB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelPermintaanMB.Location = new System.Drawing.Point(58, 256);
            this.labelPermintaanMB.Name = "labelPermintaanMB";
            this.labelPermintaanMB.Size = new System.Drawing.Size(322, 28);
            this.labelPermintaanMB.TabIndex = 90;
            this.labelPermintaanMB.Text = "Biaya Permintaan Motor Baru    :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(208, 218);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(172, 28);
            this.label7.TabIndex = 89;
            this.label7.Text = "Jenis Layanan    :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(277, 180);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 28);
            this.label6.TabIndex = 88;
            this.label6.Text = "Rating    :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(229, 142);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(151, 28);
            this.label5.TabIndex = 87;
            this.label5.Text = "Total Harga    :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(144, 103);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(236, 28);
            this.label4.TabIndex = 86;
            this.label4.Text = "Metode Pembayaran    :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(265, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 28);
            this.label2.TabIndex = 85;
            this.label2.Text = "Tanggal    :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(220, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 28);
            this.label1.TabIndex = 84;
            this.label1.Text = "Nomor Nota    :";
            // 
            // labelJenisLayanan
            // 
            this.labelJenisLayanan.AutoSize = true;
            this.labelJenisLayanan.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelJenisLayanan.Location = new System.Drawing.Point(396, 218);
            this.labelJenisLayanan.Name = "labelJenisLayanan";
            this.labelJenisLayanan.Size = new System.Drawing.Size(183, 28);
            this.labelJenisLayanan.TabIndex = 83;
            this.labelJenisLayanan.Text = "Nilai Jenis Layanan";
            // 
            // buttonKeluar
            // 
            this.buttonKeluar.BackColor = System.Drawing.Color.Khaki;
            this.buttonKeluar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonKeluar.ForeColor = System.Drawing.Color.Black;
            this.buttonKeluar.Location = new System.Drawing.Point(630, 708);
            this.buttonKeluar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonKeluar.Name = "buttonKeluar";
            this.buttonKeluar.Size = new System.Drawing.Size(157, 49);
            this.buttonKeluar.TabIndex = 84;
            this.buttonKeluar.Text = "EXIT";
            this.buttonKeluar.UseVisualStyleBackColor = false;
            this.buttonKeluar.Click += new System.EventHandler(this.buttonKeluar_Click);
            // 
            // dataGridViewNota
            // 
            this.dataGridViewNota.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNota.Location = new System.Drawing.Point(41, 506);
            this.dataGridViewNota.Name = "dataGridViewNota";
            this.dataGridViewNota.RowHeadersWidth = 51;
            this.dataGridViewNota.RowTemplate.Height = 24;
            this.dataGridViewNota.Size = new System.Drawing.Size(746, 143);
            this.dataGridViewNota.TabIndex = 85;
            this.dataGridViewNota.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewNota_CellContentClick);
            // 
            // FormNotaUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(821, 786);
            this.Controls.Add(this.dataGridViewNota);
            this.Controls.Add(this.buttonKeluar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormNotaUser";
            this.Text = "FormNotaUser";
            this.Load += new System.EventHandler(this.FormNotaUser_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNota)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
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
        private System.Windows.Forms.Label labelBiayaPermintaanDW;
        private System.Windows.Forms.Label labelNilaiDW;
        private System.Windows.Forms.Label labelNilaiMB;
        private System.Windows.Forms.Label labelPermintaanMB;
        private System.Windows.Forms.DataGridView dataGridViewNota;
    }
}