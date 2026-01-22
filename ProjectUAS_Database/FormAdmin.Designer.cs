namespace ProjectUAS_Database
{
    partial class FormAdmin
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
            this.dateTimePickerWaktuMinimal = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerWaktuMaksimal = new System.Windows.Forms.DateTimePicker();
            this.radioButtonRekapMotor = new System.Windows.Forms.RadioButton();
            this.radioButtonSemuaTransaksi = new System.Windows.Forms.RadioButton();
            this.radioButtonDriverReport = new System.Windows.Forms.RadioButton();
            this.radioButtonDriverCancel = new System.Windows.Forms.RadioButton();
            this.comboBoxAlasanCancel = new System.Windows.Forms.ComboBox();
            this.dataGridViewData = new System.Windows.Forms.DataGridView();
            this.buttonCari = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewData)).BeginInit();
            this.SuspendLayout();
            // 
            // dateTimePickerWaktuMinimal
            // 
            this.dateTimePickerWaktuMinimal.Location = new System.Drawing.Point(50, 85);
            this.dateTimePickerWaktuMinimal.Name = "dateTimePickerWaktuMinimal";
            this.dateTimePickerWaktuMinimal.Size = new System.Drawing.Size(315, 22);
            this.dateTimePickerWaktuMinimal.TabIndex = 0;
            // 
            // dateTimePickerWaktuMaksimal
            // 
            this.dateTimePickerWaktuMaksimal.Location = new System.Drawing.Point(50, 131);
            this.dateTimePickerWaktuMaksimal.Name = "dateTimePickerWaktuMaksimal";
            this.dateTimePickerWaktuMaksimal.Size = new System.Drawing.Size(315, 22);
            this.dateTimePickerWaktuMaksimal.TabIndex = 1;
            // 
            // radioButtonRekapMotor
            // 
            this.radioButtonRekapMotor.AutoSize = true;
            this.radioButtonRekapMotor.Location = new System.Drawing.Point(50, 189);
            this.radioButtonRekapMotor.Name = "radioButtonRekapMotor";
            this.radioButtonRekapMotor.Size = new System.Drawing.Size(106, 20);
            this.radioButtonRekapMotor.TabIndex = 2;
            this.radioButtonRekapMotor.TabStop = true;
            this.radioButtonRekapMotor.Text = "Rekap Motor";
            this.radioButtonRekapMotor.UseVisualStyleBackColor = true;
            // 
            // radioButtonSemuaTransaksi
            // 
            this.radioButtonSemuaTransaksi.AutoSize = true;
            this.radioButtonSemuaTransaksi.Location = new System.Drawing.Point(262, 189);
            this.radioButtonSemuaTransaksi.Name = "radioButtonSemuaTransaksi";
            this.radioButtonSemuaTransaksi.Size = new System.Drawing.Size(178, 20);
            this.radioButtonSemuaTransaksi.TabIndex = 4;
            this.radioButtonSemuaTransaksi.TabStop = true;
            this.radioButtonSemuaTransaksi.Text = "Rekap Semua Transaksi";
            this.radioButtonSemuaTransaksi.UseVisualStyleBackColor = true;
            // 
            // radioButtonDriverReport
            // 
            this.radioButtonDriverReport.AutoSize = true;
            this.radioButtonDriverReport.Location = new System.Drawing.Point(50, 237);
            this.radioButtonDriverReport.Name = "radioButtonDriverReport";
            this.radioButtonDriverReport.Size = new System.Drawing.Size(108, 20);
            this.radioButtonDriverReport.TabIndex = 5;
            this.radioButtonDriverReport.TabStop = true;
            this.radioButtonDriverReport.Text = "Driver Report";
            this.radioButtonDriverReport.UseVisualStyleBackColor = true;
            // 
            // radioButtonDriverCancel
            // 
            this.radioButtonDriverCancel.AutoSize = true;
            this.radioButtonDriverCancel.Location = new System.Drawing.Point(262, 237);
            this.radioButtonDriverCancel.Name = "radioButtonDriverCancel";
            this.radioButtonDriverCancel.Size = new System.Drawing.Size(109, 20);
            this.radioButtonDriverCancel.TabIndex = 6;
            this.radioButtonDriverCancel.TabStop = true;
            this.radioButtonDriverCancel.Text = "Driver Cancel";
            this.radioButtonDriverCancel.UseVisualStyleBackColor = true;
            this.radioButtonDriverCancel.CheckedChanged += new System.EventHandler(this.radioButtonDriverCancel_CheckedChanged);
            // 
            // comboBoxAlasanCancel
            // 
            this.comboBoxAlasanCancel.FormattingEnabled = true;
            this.comboBoxAlasanCancel.Items.AddRange(new object[] {
            "Driver terlalu lama",
            "Ganti rencana",
            "Harga mahal",
            "Salah lokasi",
            "Other"});
            this.comboBoxAlasanCancel.Location = new System.Drawing.Point(400, 133);
            this.comboBoxAlasanCancel.Name = "comboBoxAlasanCancel";
            this.comboBoxAlasanCancel.Size = new System.Drawing.Size(121, 24);
            this.comboBoxAlasanCancel.TabIndex = 7;
            // 
            // dataGridViewData
            // 
            this.dataGridViewData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewData.Location = new System.Drawing.Point(37, 291);
            this.dataGridViewData.Name = "dataGridViewData";
            this.dataGridViewData.RowHeadersWidth = 51;
            this.dataGridViewData.RowTemplate.Height = 24;
            this.dataGridViewData.Size = new System.Drawing.Size(845, 254);
            this.dataGridViewData.TabIndex = 8;
            // 
            // buttonCari
            // 
            this.buttonCari.Location = new System.Drawing.Point(434, 231);
            this.buttonCari.Name = "buttonCari";
            this.buttonCari.Size = new System.Drawing.Size(87, 32);
            this.buttonCari.TabIndex = 9;
            this.buttonCari.Text = "Cari";
            this.buttonCari.UseVisualStyleBackColor = true;
            this.buttonCari.Click += new System.EventHandler(this.buttonCari_Click);
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 606);
            this.Controls.Add(this.buttonCari);
            this.Controls.Add(this.dataGridViewData);
            this.Controls.Add(this.comboBoxAlasanCancel);
            this.Controls.Add(this.radioButtonDriverCancel);
            this.Controls.Add(this.radioButtonDriverReport);
            this.Controls.Add(this.radioButtonSemuaTransaksi);
            this.Controls.Add(this.radioButtonRekapMotor);
            this.Controls.Add(this.dateTimePickerWaktuMaksimal);
            this.Controls.Add(this.dateTimePickerWaktuMinimal);
            this.Name = "FormAdmin";
            this.Text = "FormAdmin";
            this.Load += new System.EventHandler(this.FormAdmin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dateTimePickerWaktuMinimal;
        private System.Windows.Forms.DateTimePicker dateTimePickerWaktuMaksimal;
        private System.Windows.Forms.RadioButton radioButtonRekapMotor;
        private System.Windows.Forms.RadioButton radioButtonSemuaTransaksi;
        private System.Windows.Forms.RadioButton radioButtonDriverReport;
        private System.Windows.Forms.RadioButton radioButtonDriverCancel;
        private System.Windows.Forms.ComboBox comboBoxAlasanCancel;
        private System.Windows.Forms.DataGridView dataGridViewData;
        private System.Windows.Forms.Button buttonCari;
    }
}