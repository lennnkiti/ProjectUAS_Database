namespace ProjectUAS_Database
{
    partial class FormDetailNotaPesanan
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
            this.groupBoxNota = new System.Windows.Forms.GroupBox();
            this.labelTotalHargaValue = new System.Windows.Forms.Label();
            this.dataGridViewDetailJual = new System.Windows.Forms.DataGridView();
            this.labelTotalHargaText = new System.Windows.Forms.Label();
            this.groupBoxData = new System.Windows.Forms.GroupBox();
            this.labelTanggalValue = new System.Windows.Forms.Label();
            this.labelTanggalText = new System.Windows.Forms.Label();
            this.labelNoNotaValue = new System.Windows.Forms.Label();
            this.labelNoNotaText = new System.Windows.Forms.Label();
            this.buttonBatal = new System.Windows.Forms.Button();
            this.groupBoxNota.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDetailJual)).BeginInit();
            this.groupBoxData.SuspendLayout();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.SteelBlue;
            this.label3.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(8, 2);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(1035, 44);
            this.label3.TabIndex = 86;
            this.label3.Text = "Detail Nota Jual";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBoxNota
            // 
            this.groupBoxNota.Controls.Add(this.labelTotalHargaValue);
            this.groupBoxNota.Controls.Add(this.dataGridViewDetailJual);
            this.groupBoxNota.Controls.Add(this.labelTotalHargaText);
            this.groupBoxNota.Location = new System.Drawing.Point(8, 216);
            this.groupBoxNota.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxNota.Name = "groupBoxNota";
            this.groupBoxNota.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxNota.Size = new System.Drawing.Size(1035, 337);
            this.groupBoxNota.TabIndex = 88;
            this.groupBoxNota.TabStop = false;
            this.groupBoxNota.Enter += new System.EventHandler(this.groupBoxNota_Enter);
            // 
            // labelTotalHargaValue
            // 
            this.labelTotalHargaValue.AutoSize = true;
            this.labelTotalHargaValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalHargaValue.Location = new System.Drawing.Point(191, 294);
            this.labelTotalHargaValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTotalHargaValue.Name = "labelTotalHargaValue";
            this.labelTotalHargaValue.Size = new System.Drawing.Size(23, 25);
            this.labelTotalHargaValue.TabIndex = 78;
            this.labelTotalHargaValue.Text = "0";
            // 
            // dataGridViewDetailJual
            // 
            this.dataGridViewDetailJual.AllowUserToAddRows = false;
            this.dataGridViewDetailJual.AllowUserToDeleteRows = false;
            this.dataGridViewDetailJual.AllowUserToResizeColumns = false;
            this.dataGridViewDetailJual.AllowUserToResizeRows = false;
            this.dataGridViewDetailJual.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDetailJual.Location = new System.Drawing.Point(12, 23);
            this.dataGridViewDetailJual.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewDetailJual.Name = "dataGridViewDetailJual";
            this.dataGridViewDetailJual.RowHeadersWidth = 51;
            this.dataGridViewDetailJual.Size = new System.Drawing.Size(1015, 256);
            this.dataGridViewDetailJual.TabIndex = 9;
            this.dataGridViewDetailJual.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewDetailJual_CellContentClick);
            // 
            // labelTotalHargaText
            // 
            this.labelTotalHargaText.AutoSize = true;
            this.labelTotalHargaText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalHargaText.Location = new System.Drawing.Point(16, 294);
            this.labelTotalHargaText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTotalHargaText.Name = "labelTotalHargaText";
            this.labelTotalHargaText.Size = new System.Drawing.Size(154, 25);
            this.labelTotalHargaText.TabIndex = 10;
            this.labelTotalHargaText.Text = "Total Harga : Rp";
            // 
            // groupBoxData
            // 
            this.groupBoxData.Controls.Add(this.labelTanggalValue);
            this.groupBoxData.Controls.Add(this.labelTanggalText);
            this.groupBoxData.Controls.Add(this.labelNoNotaValue);
            this.groupBoxData.Controls.Add(this.labelNoNotaText);
            this.groupBoxData.Location = new System.Drawing.Point(8, 62);
            this.groupBoxData.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxData.Name = "groupBoxData";
            this.groupBoxData.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxData.Size = new System.Drawing.Size(1035, 146);
            this.groupBoxData.TabIndex = 87;
            this.groupBoxData.TabStop = false;
            // 
            // labelTanggalValue
            // 
            this.labelTanggalValue.AutoSize = true;
            this.labelTanggalValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTanggalValue.Location = new System.Drawing.Point(674, 57);
            this.labelTanggalValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTanggalValue.Name = "labelTanggalValue";
            this.labelTanggalValue.Size = new System.Drawing.Size(104, 25);
            this.labelTanggalValue.TabIndex = 5;
            this.labelTanggalValue.Text = "Tgl Hari ini";
            // 
            // labelTanggalText
            // 
            this.labelTanggalText.AutoSize = true;
            this.labelTanggalText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTanggalText.Location = new System.Drawing.Point(566, 57);
            this.labelTanggalText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTanggalText.Name = "labelTanggalText";
            this.labelTanggalText.Size = new System.Drawing.Size(100, 25);
            this.labelTanggalText.TabIndex = 4;
            this.labelTanggalText.Text = "Tanggal : ";
            // 
            // labelNoNotaValue
            // 
            this.labelNoNotaValue.AutoSize = true;
            this.labelNoNotaValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNoNotaValue.Location = new System.Drawing.Point(163, 57);
            this.labelNoNotaValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNoNotaValue.Name = "labelNoNotaValue";
            this.labelNoNotaValue.Size = new System.Drawing.Size(141, 25);
            this.labelNoNotaValue.TabIndex = 1;
            this.labelNoNotaValue.Text = "Hasil Generate";
            // 
            // labelNoNotaText
            // 
            this.labelNoNotaText.AutoSize = true;
            this.labelNoNotaText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNoNotaText.Location = new System.Drawing.Point(56, 57);
            this.labelNoNotaText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNoNotaText.Name = "labelNoNotaText";
            this.labelNoNotaText.Size = new System.Drawing.Size(99, 25);
            this.labelNoNotaText.TabIndex = 0;
            this.labelNoNotaText.Text = "No Nota : ";
            // 
            // buttonBatal
            // 
            this.buttonBatal.BackColor = System.Drawing.SystemColors.Highlight;
            this.buttonBatal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBatal.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.buttonBatal.Location = new System.Drawing.Point(880, 560);
            this.buttonBatal.Margin = new System.Windows.Forms.Padding(4);
            this.buttonBatal.Name = "buttonBatal";
            this.buttonBatal.Size = new System.Drawing.Size(163, 54);
            this.buttonBatal.TabIndex = 89;
            this.buttonBatal.Text = "Batal";
            this.buttonBatal.UseVisualStyleBackColor = false;
            // 
            // FormDetailNotaPesanan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 617);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBoxNota);
            this.Controls.Add(this.groupBoxData);
            this.Controls.Add(this.buttonBatal);
            this.Name = "FormDetailNotaPesanan";
            this.Text = "FormDetailNotaPesanan";
            this.Load += new System.EventHandler(this.FormDetailNotaPesanan_Load);
            this.groupBoxNota.ResumeLayout(false);
            this.groupBoxNota.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDetailJual)).EndInit();
            this.groupBoxData.ResumeLayout(false);
            this.groupBoxData.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBoxNota;
        private System.Windows.Forms.Label labelTotalHargaValue;
        private System.Windows.Forms.DataGridView dataGridViewDetailJual;
        private System.Windows.Forms.Label labelTotalHargaText;
        private System.Windows.Forms.GroupBox groupBoxData;
        private System.Windows.Forms.Label labelTanggalValue;
        private System.Windows.Forms.Label labelTanggalText;
        private System.Windows.Forms.Label labelNoNotaValue;
        private System.Windows.Forms.Label labelNoNotaText;
        private System.Windows.Forms.Button buttonBatal;
    }
}