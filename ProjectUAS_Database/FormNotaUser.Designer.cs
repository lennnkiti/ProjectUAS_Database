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
            this.btnKeluar = new System.Windows.Forms.Button();
            this.btnLihatDetail = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.labelNomorNota = new System.Windows.Forms.Label();
            this.labelTanggal = new System.Windows.Forms.Label();
            this.labelMethodPembayaran = new System.Windows.Forms.Label();
            this.labelTotalHarga = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnKeluar
            // 
            this.btnKeluar.BackColor = System.Drawing.Color.SteelBlue;
            this.btnKeluar.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKeluar.ForeColor = System.Drawing.Color.White;
            this.btnKeluar.Location = new System.Drawing.Point(688, 452);
            this.btnKeluar.Margin = new System.Windows.Forms.Padding(4);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(157, 49);
            this.btnKeluar.TabIndex = 76;
            this.btnKeluar.Text = "&KELUAR";
            this.btnKeluar.UseVisualStyleBackColor = false;
            // 
            // btnLihatDetail
            // 
            this.btnLihatDetail.BackColor = System.Drawing.Color.SteelBlue;
            this.btnLihatDetail.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLihatDetail.ForeColor = System.Drawing.Color.White;
            this.btnLihatDetail.Location = new System.Drawing.Point(12, 452);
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
            this.label3.BackColor = System.Drawing.Color.SteelBlue;
            this.label3.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(13, 9);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(832, 44);
            this.label3.TabIndex = 77;
            this.label3.Text = "DAFTAR NOTA JUAL";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelNomorNota
            // 
            this.labelNomorNota.AutoSize = true;
            this.labelNomorNota.Location = new System.Drawing.Point(63, 116);
            this.labelNomorNota.Name = "labelNomorNota";
            this.labelNomorNota.Size = new System.Drawing.Size(44, 16);
            this.labelNomorNota.TabIndex = 78;
            this.labelNomorNota.Text = "label1";
            // 
            // labelTanggal
            // 
            this.labelTanggal.AutoSize = true;
            this.labelTanggal.Location = new System.Drawing.Point(63, 174);
            this.labelTanggal.Name = "labelTanggal";
            this.labelTanggal.Size = new System.Drawing.Size(44, 16);
            this.labelTanggal.TabIndex = 79;
            this.labelTanggal.Text = "label1";
            // 
            // labelMethodPembayaran
            // 
            this.labelMethodPembayaran.AutoSize = true;
            this.labelMethodPembayaran.Location = new System.Drawing.Point(63, 217);
            this.labelMethodPembayaran.Name = "labelMethodPembayaran";
            this.labelMethodPembayaran.Size = new System.Drawing.Size(44, 16);
            this.labelMethodPembayaran.TabIndex = 80;
            this.labelMethodPembayaran.Text = "label2";
            // 
            // labelTotalHarga
            // 
            this.labelTotalHarga.AutoSize = true;
            this.labelTotalHarga.Location = new System.Drawing.Point(63, 253);
            this.labelTotalHarga.Name = "labelTotalHarga";
            this.labelTotalHarga.Size = new System.Drawing.Size(44, 16);
            this.labelTotalHarga.TabIndex = 81;
            this.labelTotalHarga.Text = "label2";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(63, 290);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 82;
            this.label1.Text = "label2";
            // 
            // FormNotaUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1245, 766);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelTotalHarga);
            this.Controls.Add(this.labelMethodPembayaran);
            this.Controls.Add(this.labelTanggal);
            this.Controls.Add(this.labelNomorNota);
            this.Controls.Add(this.btnKeluar);
            this.Controls.Add(this.btnLihatDetail);
            this.Controls.Add(this.label3);
            this.Name = "FormNotaUser";
            this.Text = "FormNotaUser";
            this.Load += new System.EventHandler(this.FormNotaUser_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Button btnLihatDetail;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelNomorNota;
        private System.Windows.Forms.Label labelTanggal;
        private System.Windows.Forms.Label labelMethodPembayaran;
        private System.Windows.Forms.Label labelTotalHarga;
        private System.Windows.Forms.Label label1;
    }
}