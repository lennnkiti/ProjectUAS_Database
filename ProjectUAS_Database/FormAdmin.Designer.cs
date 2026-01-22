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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.buttonKeluar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewData)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dateTimePickerWaktuMinimal
            // 
            this.dateTimePickerWaktuMinimal.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.dateTimePickerWaktuMinimal.Location = new System.Drawing.Point(24, 36);
            this.dateTimePickerWaktuMinimal.Name = "dateTimePickerWaktuMinimal";
            this.dateTimePickerWaktuMinimal.Size = new System.Drawing.Size(282, 27);
            this.dateTimePickerWaktuMinimal.TabIndex = 0;
            // 
            // dateTimePickerWaktuMaksimal
            // 
            this.dateTimePickerWaktuMaksimal.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.dateTimePickerWaktuMaksimal.Location = new System.Drawing.Point(24, 73);
            this.dateTimePickerWaktuMaksimal.Name = "dateTimePickerWaktuMaksimal";
            this.dateTimePickerWaktuMaksimal.Size = new System.Drawing.Size(282, 27);
            this.dateTimePickerWaktuMaksimal.TabIndex = 1;
            // 
            // radioButtonRekapMotor
            // 
            this.radioButtonRekapMotor.AutoSize = true;
            this.radioButtonRekapMotor.BackColor = System.Drawing.Color.Beige;
            this.radioButtonRekapMotor.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.radioButtonRekapMotor.Location = new System.Drawing.Point(24, 143);
            this.radioButtonRekapMotor.Name = "radioButtonRekapMotor";
            this.radioButtonRekapMotor.Size = new System.Drawing.Size(150, 32);
            this.radioButtonRekapMotor.TabIndex = 2;
            this.radioButtonRekapMotor.TabStop = true;
            this.radioButtonRekapMotor.Text = "Rekap Motor";
            this.radioButtonRekapMotor.UseVisualStyleBackColor = false;
            // 
            // radioButtonSemuaTransaksi
            // 
            this.radioButtonSemuaTransaksi.AutoSize = true;
            this.radioButtonSemuaTransaksi.BackColor = System.Drawing.Color.Beige;
            this.radioButtonSemuaTransaksi.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.radioButtonSemuaTransaksi.Location = new System.Drawing.Point(236, 143);
            this.radioButtonSemuaTransaksi.Name = "radioButtonSemuaTransaksi";
            this.radioButtonSemuaTransaksi.Size = new System.Drawing.Size(244, 32);
            this.radioButtonSemuaTransaksi.TabIndex = 4;
            this.radioButtonSemuaTransaksi.TabStop = true;
            this.radioButtonSemuaTransaksi.Text = "Rekap Semua Transaksi";
            this.radioButtonSemuaTransaksi.UseVisualStyleBackColor = false;
            // 
            // radioButtonDriverReport
            // 
            this.radioButtonDriverReport.AutoSize = true;
            this.radioButtonDriverReport.BackColor = System.Drawing.Color.Beige;
            this.radioButtonDriverReport.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.radioButtonDriverReport.Location = new System.Drawing.Point(24, 183);
            this.radioButtonDriverReport.Name = "radioButtonDriverReport";
            this.radioButtonDriverReport.Size = new System.Drawing.Size(154, 32);
            this.radioButtonDriverReport.TabIndex = 5;
            this.radioButtonDriverReport.TabStop = true;
            this.radioButtonDriverReport.Text = "Driver Report";
            this.radioButtonDriverReport.UseVisualStyleBackColor = false;
            // 
            // radioButtonDriverCancel
            // 
            this.radioButtonDriverCancel.AutoSize = true;
            this.radioButtonDriverCancel.BackColor = System.Drawing.Color.Beige;
            this.radioButtonDriverCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.radioButtonDriverCancel.Location = new System.Drawing.Point(236, 183);
            this.radioButtonDriverCancel.Name = "radioButtonDriverCancel";
            this.radioButtonDriverCancel.Size = new System.Drawing.Size(152, 32);
            this.radioButtonDriverCancel.TabIndex = 6;
            this.radioButtonDriverCancel.TabStop = true;
            this.radioButtonDriverCancel.Text = "Driver Cancel";
            this.radioButtonDriverCancel.UseVisualStyleBackColor = false;
            this.radioButtonDriverCancel.CheckedChanged += new System.EventHandler(this.radioButtonDriverCancel_CheckedChanged);
            // 
            // comboBoxAlasanCancel
            // 
            this.comboBoxAlasanCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.comboBoxAlasanCancel.FormattingEnabled = true;
            this.comboBoxAlasanCancel.Items.AddRange(new object[] {
            "Driver terlalu lama",
            "Ganti rencana",
            "Harga mahal",
            "Salah lokasi",
            "Other"});
            this.comboBoxAlasanCancel.Location = new System.Drawing.Point(350, 75);
            this.comboBoxAlasanCancel.Name = "comboBoxAlasanCancel";
            this.comboBoxAlasanCancel.Size = new System.Drawing.Size(263, 28);
            this.comboBoxAlasanCancel.TabIndex = 7;
            // 
            // dataGridViewData
            // 
            this.dataGridViewData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewData.Location = new System.Drawing.Point(59, 380);
            this.dataGridViewData.Name = "dataGridViewData";
            this.dataGridViewData.RowHeadersWidth = 51;
            this.dataGridViewData.RowTemplate.Height = 24;
            this.dataGridViewData.Size = new System.Drawing.Size(860, 222);
            this.dataGridViewData.TabIndex = 8;
            this.dataGridViewData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewData_CellContentClick);
            // 
            // buttonCari
            // 
            this.buttonCari.BackColor = System.Drawing.Color.Khaki;
            this.buttonCari.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonCari.Location = new System.Drawing.Point(712, 183);
            this.buttonCari.Name = "buttonCari";
            this.buttonCari.Size = new System.Drawing.Size(128, 36);
            this.buttonCari.TabIndex = 9;
            this.buttonCari.Text = "Cari";
            this.buttonCari.UseVisualStyleBackColor = false;
            this.buttonCari.Click += new System.EventHandler(this.buttonCari_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Beige;
            this.panel1.Controls.Add(this.radioButtonSemuaTransaksi);
            this.panel1.Controls.Add(this.buttonCari);
            this.panel1.Controls.Add(this.dateTimePickerWaktuMinimal);
            this.panel1.Controls.Add(this.dateTimePickerWaktuMaksimal);
            this.panel1.Controls.Add(this.comboBoxAlasanCancel);
            this.panel1.Controls.Add(this.radioButtonRekapMotor);
            this.panel1.Controls.Add(this.radioButtonDriverCancel);
            this.panel1.Controls.Add(this.radioButtonDriverReport);
            this.panel1.Location = new System.Drawing.Point(59, 123);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(860, 235);
            this.panel1.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Khaki;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(59, 35);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(860, 73);
            this.label3.TabIndex = 79;
            this.label3.Text = "WELCOME!";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonKeluar
            // 
            this.buttonKeluar.BackColor = System.Drawing.Color.Khaki;
            this.buttonKeluar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonKeluar.ForeColor = System.Drawing.Color.Black;
            this.buttonKeluar.Location = new System.Drawing.Point(762, 620);
            this.buttonKeluar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonKeluar.Name = "buttonKeluar";
            this.buttonKeluar.Size = new System.Drawing.Size(157, 49);
            this.buttonKeluar.TabIndex = 86;
            this.buttonKeluar.Text = "EXIT";
            this.buttonKeluar.UseVisualStyleBackColor = false;
            this.buttonKeluar.Click += new System.EventHandler(this.buttonKeluar_Click);
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(981, 706);
            this.Controls.Add(this.buttonKeluar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dataGridViewData);
            this.Controls.Add(this.panel1);
            this.Name = "FormAdmin";
            this.Text = "FormAdmin";
            this.Load += new System.EventHandler(this.FormAdmin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewData)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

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
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonKeluar;
    }
}