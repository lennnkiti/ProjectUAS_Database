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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.labelPlatNomor = new System.Windows.Forms.Label();
            this.labelMerkKendaraan = new System.Windows.Forms.Label();
            this.labelNamaDriver = new System.Windows.Forms.Label();
            this.buttonBatal = new System.Windows.Forms.Button();
            this.comboBoxAlasan = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonKirim
            // 
            this.buttonKirim.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonKirim.Location = new System.Drawing.Point(516, 529);
            this.buttonKirim.Margin = new System.Windows.Forms.Padding(4);
            this.buttonKirim.Name = "buttonKirim";
            this.buttonKirim.Size = new System.Drawing.Size(133, 43);
            this.buttonKirim.TabIndex = 75;
            this.buttonKirim.Text = "Kirim";
            this.buttonKirim.UseVisualStyleBackColor = true;
            this.buttonKirim.Click += new System.EventHandler(this.buttonKirim_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Window;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(51, 34);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(439, 69);
            this.panel1.TabIndex = 74;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Window;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(151, 14);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 41);
            this.label1.TabIndex = 65;
            this.label1.Text = "REPORT";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Window;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(44, 323);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(550, 41);
            this.label2.TabIndex = 81;
            this.label2.Text = "Kenapa anda ingin melakukan cancel?";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.Window;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(205, 282);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 41);
            this.label6.TabIndex = 80;
            // 
            // labelPlatNomor
            // 
            this.labelPlatNomor.AutoSize = true;
            this.labelPlatNomor.BackColor = System.Drawing.SystemColors.Window;
            this.labelPlatNomor.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlatNomor.Location = new System.Drawing.Point(44, 186);
            this.labelPlatNomor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPlatNomor.Name = "labelPlatNomor";
            this.labelPlatNomor.Size = new System.Drawing.Size(132, 41);
            this.labelPlatNomor.TabIndex = 79;
            this.labelPlatNomor.Text = "REPORT";
            // 
            // labelMerkKendaraan
            // 
            this.labelMerkKendaraan.AutoSize = true;
            this.labelMerkKendaraan.BackColor = System.Drawing.SystemColors.Window;
            this.labelMerkKendaraan.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMerkKendaraan.Location = new System.Drawing.Point(44, 238);
            this.labelMerkKendaraan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMerkKendaraan.Name = "labelMerkKendaraan";
            this.labelMerkKendaraan.Size = new System.Drawing.Size(132, 41);
            this.labelMerkKendaraan.TabIndex = 78;
            this.labelMerkKendaraan.Text = "REPORT";
            // 
            // labelNamaDriver
            // 
            this.labelNamaDriver.AutoSize = true;
            this.labelNamaDriver.BackColor = System.Drawing.SystemColors.Window;
            this.labelNamaDriver.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNamaDriver.Location = new System.Drawing.Point(44, 130);
            this.labelNamaDriver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNamaDriver.Name = "labelNamaDriver";
            this.labelNamaDriver.Size = new System.Drawing.Size(132, 41);
            this.labelNamaDriver.TabIndex = 76;
            this.labelNamaDriver.Text = "REPORT";
            // 
            // buttonBatal
            // 
            this.buttonBatal.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBatal.Location = new System.Drawing.Point(51, 529);
            this.buttonBatal.Margin = new System.Windows.Forms.Padding(4);
            this.buttonBatal.Name = "buttonBatal";
            this.buttonBatal.Size = new System.Drawing.Size(133, 43);
            this.buttonBatal.TabIndex = 77;
            this.buttonBatal.Text = "Batal";
            this.buttonBatal.UseVisualStyleBackColor = true;
            this.buttonBatal.Click += new System.EventHandler(this.buttonBatal_Click);
            // 
            // comboBoxAlasan
            // 
            this.comboBoxAlasan.FormattingEnabled = true;
            this.comboBoxAlasan.Items.AddRange(new object[] {
            "Driver terlalu lama",
            "",
            "Ganti rencana",
            "",
            "Harga mahal",
            "",
            "Salah lokasi"});
            this.comboBoxAlasan.Location = new System.Drawing.Point(51, 385);
            this.comboBoxAlasan.Name = "comboBoxAlasan";
            this.comboBoxAlasan.Size = new System.Drawing.Size(356, 24);
            this.comboBoxAlasan.TabIndex = 82;
            // 
            // FormCancel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 607);
            this.Controls.Add(this.comboBoxAlasan);
            this.Controls.Add(this.buttonKirim);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.labelPlatNomor);
            this.Controls.Add(this.labelMerkKendaraan);
            this.Controls.Add(this.labelNamaDriver);
            this.Controls.Add(this.buttonBatal);
            this.Name = "FormCancel";
            this.Text = "FormCancel";
            this.Load += new System.EventHandler(this.FormCancel_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonKirim;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label labelPlatNomor;
        private System.Windows.Forms.Label labelMerkKendaraan;
        private System.Windows.Forms.Label labelNamaDriver;
        private System.Windows.Forms.Button buttonBatal;
        private System.Windows.Forms.ComboBox comboBoxAlasan;
    }
}