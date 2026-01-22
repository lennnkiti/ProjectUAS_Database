namespace ProjectUAS_Database
{
    partial class FormCancel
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelTextReport = new System.Windows.Forms.Label();
            this.labelTextKnpCancel = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.labelPlatNomor = new System.Windows.Forms.Label();
            this.labelMerkKendaraan = new System.Windows.Forms.Label();
            this.labelNamaDriver = new System.Windows.Forms.Label();
            this.buttonBatal = new System.Windows.Forms.Button();
            this.comboBoxAlasan = new System.Windows.Forms.ComboBox();
            this.labelTextInfoDriver = new System.Windows.Forms.Label();
            this.textBoxOtherReason = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonKirim
            // 
            this.buttonKirim.BackColor = System.Drawing.Color.Khaki;
            this.buttonKirim.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonKirim.Location = new System.Drawing.Point(420, 569);
            this.buttonKirim.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonKirim.Name = "buttonKirim";
            this.buttonKirim.Size = new System.Drawing.Size(133, 43);
            this.buttonKirim.TabIndex = 75;
            this.buttonKirim.Text = "Kirim";
            this.buttonKirim.UseVisualStyleBackColor = false;
            this.buttonKirim.Click += new System.EventHandler(this.buttonKirim_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Khaki;
            this.panel1.Controls.Add(this.labelTextReport);
            this.panel1.Location = new System.Drawing.Point(35, 32);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(517, 68);
            this.panel1.TabIndex = 74;
            // 
            // labelTextReport
            // 
            this.labelTextReport.AutoSize = true;
            this.labelTextReport.BackColor = System.Drawing.Color.Khaki;
            this.labelTextReport.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTextReport.Location = new System.Drawing.Point(193, 16);
            this.labelTextReport.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTextReport.Name = "labelTextReport";
            this.labelTextReport.Size = new System.Drawing.Size(142, 35);
            this.labelTextReport.TabIndex = 65;
            this.labelTextReport.Text = "CANCEL";
            // 
            // labelTextKnpCancel
            // 
            this.labelTextKnpCancel.AutoSize = true;
            this.labelTextKnpCancel.BackColor = System.Drawing.Color.Beige;
            this.labelTextKnpCancel.Font = new System.Drawing.Font("Segoe UI Black", 13.35F, System.Drawing.FontStyle.Bold);
            this.labelTextKnpCancel.Location = new System.Drawing.Point(36, 245);
            this.labelTextKnpCancel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTextKnpCancel.Name = "labelTextKnpCancel";
            this.labelTextKnpCancel.Size = new System.Drawing.Size(437, 31);
            this.labelTextKnpCancel.TabIndex = 81;
            this.labelTextKnpCancel.Text = "Kenapa anda ingin melakukan cancel?";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.Window;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(217, 343);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 41);
            this.label6.TabIndex = 80;
            // 
            // labelPlatNomor
            // 
            this.labelPlatNomor.AutoSize = true;
            this.labelPlatNomor.BackColor = System.Drawing.Color.Beige;
            this.labelPlatNomor.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlatNomor.Location = new System.Drawing.Point(36, 142);
            this.labelPlatNomor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPlatNomor.Name = "labelPlatNomor";
            this.labelPlatNomor.Size = new System.Drawing.Size(119, 32);
            this.labelPlatNomor.TabIndex = 79;
            this.labelPlatNomor.Text = "L 1690 TD";
            // 
            // labelMerkKendaraan
            // 
            this.labelMerkKendaraan.AutoSize = true;
            this.labelMerkKendaraan.BackColor = System.Drawing.Color.Beige;
            this.labelMerkKendaraan.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMerkKendaraan.Location = new System.Drawing.Point(36, 191);
            this.labelMerkKendaraan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMerkKendaraan.Name = "labelMerkKendaraan";
            this.labelMerkKendaraan.Size = new System.Drawing.Size(297, 32);
            this.labelMerkKendaraan.TabIndex = 78;
            this.labelMerkKendaraan.Text = "Suzuki Karimum Wagon R";
            // 
            // labelNamaDriver
            // 
            this.labelNamaDriver.AutoSize = true;
            this.labelNamaDriver.BackColor = System.Drawing.Color.Beige;
            this.labelNamaDriver.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNamaDriver.Location = new System.Drawing.Point(36, 91);
            this.labelNamaDriver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNamaDriver.Name = "labelNamaDriver";
            this.labelNamaDriver.Size = new System.Drawing.Size(162, 32);
            this.labelNamaDriver.TabIndex = 76;
            this.labelNamaDriver.Text = "Han Christina";
            // 
            // buttonBatal
            // 
            this.buttonBatal.BackColor = System.Drawing.Color.Khaki;
            this.buttonBatal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonBatal.Location = new System.Drawing.Point(35, 569);
            this.buttonBatal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonBatal.Name = "buttonBatal";
            this.buttonBatal.Size = new System.Drawing.Size(133, 43);
            this.buttonBatal.TabIndex = 77;
            this.buttonBatal.Text = "Back";
            this.buttonBatal.UseVisualStyleBackColor = false;
            this.buttonBatal.Click += new System.EventHandler(this.buttonBatal_Click);
            // 
            // comboBoxAlasan
            // 
            this.comboBoxAlasan.FormattingEnabled = true;
            this.comboBoxAlasan.Items.AddRange(new object[] {
            "Driver terlalu lama",
            "Ganti rencana",
            "Harga mahal",
            "Salah lokasi",
            "Other"});
            this.comboBoxAlasan.Location = new System.Drawing.Point(43, 294);
            this.comboBoxAlasan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxAlasan.Name = "comboBoxAlasan";
            this.comboBoxAlasan.Size = new System.Drawing.Size(431, 24);
            this.comboBoxAlasan.TabIndex = 82;
            this.comboBoxAlasan.SelectedIndexChanged += new System.EventHandler(this.comboBoxAlasan_SelectedIndexChanged);
            // 
            // labelTextInfoDriver
            // 
            this.labelTextInfoDriver.AutoSize = true;
            this.labelTextInfoDriver.BackColor = System.Drawing.Color.Beige;
            this.labelTextInfoDriver.Font = new System.Drawing.Font("Segoe UI Black", 13.35F, System.Drawing.FontStyle.Bold);
            this.labelTextInfoDriver.Location = new System.Drawing.Point(36, 37);
            this.labelTextInfoDriver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTextInfoDriver.Name = "labelTextInfoDriver";
            this.labelTextInfoDriver.Size = new System.Drawing.Size(201, 31);
            this.labelTextInfoDriver.TabIndex = 83;
            this.labelTextInfoDriver.Text = "Informasi Driver";
            // 
            // textBoxOtherReason
            // 
            this.textBoxOtherReason.Location = new System.Drawing.Point(43, 324);
            this.textBoxOtherReason.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxOtherReason.Multiline = true;
            this.textBoxOtherReason.Name = "textBoxOtherReason";
            this.textBoxOtherReason.Size = new System.Drawing.Size(431, 64);
            this.textBoxOtherReason.TabIndex = 84;
            this.textBoxOtherReason.Visible = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Beige;
            this.panel2.Controls.Add(this.textBoxOtherReason);
            this.panel2.Controls.Add(this.labelTextInfoDriver);
            this.panel2.Controls.Add(this.labelNamaDriver);
            this.panel2.Controls.Add(this.comboBoxAlasan);
            this.panel2.Controls.Add(this.labelMerkKendaraan);
            this.panel2.Controls.Add(this.labelPlatNomor);
            this.panel2.Controls.Add(this.labelTextKnpCancel);
            this.panel2.Location = new System.Drawing.Point(35, 121);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(517, 432);
            this.panel2.TabIndex = 85;
            // 
            // FormCancel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(592, 634);
            this.Controls.Add(this.buttonKirim);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.buttonBatal);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormCancel";
            this.Text = "FormCancel";
            this.Load += new System.EventHandler(this.FormCancel_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonKirim;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelTextReport;
        private System.Windows.Forms.Label labelTextKnpCancel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label labelPlatNomor;
        private System.Windows.Forms.Label labelMerkKendaraan;
        private System.Windows.Forms.Label labelNamaDriver;
        private System.Windows.Forms.Button buttonBatal;
        private System.Windows.Forms.ComboBox comboBoxAlasan;
        private System.Windows.Forms.Label labelTextInfoDriver;
        private System.Windows.Forms.TextBox textBoxOtherReason;
        private System.Windows.Forms.Panel panel2;
    }
}