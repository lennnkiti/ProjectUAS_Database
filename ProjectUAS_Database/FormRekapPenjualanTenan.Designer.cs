namespace ProjectUAS_Database
{
    partial class FormRekapPenjualanTenan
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
            this.buttonBatal = new System.Windows.Forms.Button();
            this.dgvDataRekapPenjualan = new System.Windows.Forms.DataGridView();
            this.dateTimePickerAwal = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePickerAkhir = new System.Windows.Forms.DateTimePicker();
            this.buttonTampilkan = new System.Windows.Forms.Button();
            this.labelTotalPendapatan = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDataRekapPenjualan)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Khaki;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(13, 9);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(600, 73);
            this.label3.TabIndex = 82;
            this.label3.Text = "REKAP PENJUALAN";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // buttonBatal
            // 
            this.buttonBatal.BackColor = System.Drawing.Color.Khaki;
            this.buttonBatal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonBatal.Location = new System.Drawing.Point(13, 479);
            this.buttonBatal.Margin = new System.Windows.Forms.Padding(4);
            this.buttonBatal.Name = "buttonBatal";
            this.buttonBatal.Size = new System.Drawing.Size(133, 43);
            this.buttonBatal.TabIndex = 81;
            this.buttonBatal.Text = "Back";
            this.buttonBatal.UseVisualStyleBackColor = false;
            this.buttonBatal.Click += new System.EventHandler(this.buttonBatal_Click);
            // 
            // dgvDataRekapPenjualan
            // 
            this.dgvDataRekapPenjualan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDataRekapPenjualan.Location = new System.Drawing.Point(13, 103);
            this.dgvDataRekapPenjualan.Name = "dgvDataRekapPenjualan";
            this.dgvDataRekapPenjualan.RowHeadersWidth = 51;
            this.dgvDataRekapPenjualan.RowTemplate.Height = 24;
            this.dgvDataRekapPenjualan.Size = new System.Drawing.Size(600, 360);
            this.dgvDataRekapPenjualan.TabIndex = 80;
            this.dgvDataRekapPenjualan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDataHistory_CellContentClick);
            // 
            // dateTimePickerAwal
            // 
            this.dateTimePickerAwal.Location = new System.Drawing.Point(639, 151);
            this.dateTimePickerAwal.Name = "dateTimePickerAwal";
            this.dateTimePickerAwal.Size = new System.Drawing.Size(254, 22);
            this.dateTimePickerAwal.TabIndex = 83;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(634, 102);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 28);
            this.label1.TabIndex = 85;
            this.label1.Text = "Tanggal Awal  :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(634, 193);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(160, 28);
            this.label2.TabIndex = 86;
            this.label2.Text = "Tanggal Akhir  :";
            // 
            // dateTimePickerAkhir
            // 
            this.dateTimePickerAkhir.Location = new System.Drawing.Point(639, 238);
            this.dateTimePickerAkhir.Name = "dateTimePickerAkhir";
            this.dateTimePickerAkhir.Size = new System.Drawing.Size(254, 22);
            this.dateTimePickerAkhir.TabIndex = 87;
            // 
            // buttonTampilkan
            // 
            this.buttonTampilkan.BackColor = System.Drawing.Color.Khaki;
            this.buttonTampilkan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonTampilkan.Location = new System.Drawing.Point(639, 286);
            this.buttonTampilkan.Margin = new System.Windows.Forms.Padding(4);
            this.buttonTampilkan.Name = "buttonTampilkan";
            this.buttonTampilkan.Size = new System.Drawing.Size(133, 43);
            this.buttonTampilkan.TabIndex = 88;
            this.buttonTampilkan.Text = "Cari";
            this.buttonTampilkan.UseVisualStyleBackColor = false;
            this.buttonTampilkan.Click += new System.EventHandler(this.buttonTampilkan_Click);
            // 
            // labelTotalPendapatan
            // 
            this.labelTotalPendapatan.AutoSize = true;
            this.labelTotalPendapatan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelTotalPendapatan.Location = new System.Drawing.Point(174, 479);
            this.labelTotalPendapatan.Name = "labelTotalPendapatan";
            this.labelTotalPendapatan.Size = new System.Drawing.Size(248, 28);
            this.labelTotalPendapatan.TabIndex = 89;
            this.labelTotalPendapatan.Text = "Label total pendapatan : ";
            // 
            // FormRekapPenjualanTenan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1114, 619);
            this.Controls.Add(this.labelTotalPendapatan);
            this.Controls.Add(this.buttonTampilkan);
            this.Controls.Add(this.dateTimePickerAkhir);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dateTimePickerAwal);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonBatal);
            this.Controls.Add(this.dgvDataRekapPenjualan);
            this.Name = "FormRekapPenjualanTenan";
            this.Text = "FormRekapPenjualanTenan";
            this.Load += new System.EventHandler(this.FormRekapPenjualanTenan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDataRekapPenjualan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonBatal;
        private System.Windows.Forms.DataGridView dgvDataRekapPenjualan;
        private System.Windows.Forms.DateTimePicker dateTimePickerAwal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePickerAkhir;
        private System.Windows.Forms.Button buttonTampilkan;
        private System.Windows.Forms.Label labelTotalPendapatan;
    }
}