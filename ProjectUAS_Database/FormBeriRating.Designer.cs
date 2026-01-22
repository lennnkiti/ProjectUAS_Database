namespace ProjectUAS_Database
{
    partial class FormBeriRating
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
            this.buttonSelesai = new System.Windows.Forms.Button();
            this.comboBoxRatingDriver = new System.Windows.Forms.ComboBox();
            this.buttonReport = new System.Windows.Forms.Button();
            this.labelMerkKendaraan = new System.Windows.Forms.Label();
            this.labelPlatNomor = new System.Windows.Forms.Label();
            this.labelNamaDriver = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.labelMerk = new System.Windows.Forms.Label();
            this.labelPlat = new System.Windows.Forms.Label();
            this.labelNama = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonSelesai
            // 
            this.buttonSelesai.BackColor = System.Drawing.Color.Khaki;
            this.buttonSelesai.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSelesai.Location = new System.Drawing.Point(387, 352);
            this.buttonSelesai.Margin = new System.Windows.Forms.Padding(4);
            this.buttonSelesai.Name = "buttonSelesai";
            this.buttonSelesai.Size = new System.Drawing.Size(133, 43);
            this.buttonSelesai.TabIndex = 36;
            this.buttonSelesai.Text = "Done";
            this.buttonSelesai.UseVisualStyleBackColor = false;
            this.buttonSelesai.Click += new System.EventHandler(this.buttonSelesai_Click);
            // 
            // comboBoxRatingDriver
            // 
            this.comboBoxRatingDriver.FormattingEnabled = true;
            this.comboBoxRatingDriver.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.comboBoxRatingDriver.Location = new System.Drawing.Point(250, 146);
            this.comboBoxRatingDriver.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxRatingDriver.Name = "comboBoxRatingDriver";
            this.comboBoxRatingDriver.Size = new System.Drawing.Size(185, 24);
            this.comboBoxRatingDriver.TabIndex = 37;
            // 
            // buttonReport
            // 
            this.buttonReport.BackColor = System.Drawing.Color.Khaki;
            this.buttonReport.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonReport.Location = new System.Drawing.Point(46, 352);
            this.buttonReport.Margin = new System.Windows.Forms.Padding(4);
            this.buttonReport.Name = "buttonReport";
            this.buttonReport.Size = new System.Drawing.Size(133, 43);
            this.buttonReport.TabIndex = 42;
            this.buttonReport.Text = "Report";
            this.buttonReport.UseVisualStyleBackColor = false;
            this.buttonReport.Click += new System.EventHandler(this.buttonReport_Click);
            // 
            // labelMerkKendaraan
            // 
            this.labelMerkKendaraan.AutoSize = true;
            this.labelMerkKendaraan.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelMerkKendaraan.Location = new System.Drawing.Point(278, 111);
            this.labelMerkKendaraan.Name = "labelMerkKendaraan";
            this.labelMerkKendaraan.Size = new System.Drawing.Size(154, 28);
            this.labelMerkKendaraan.TabIndex = 45;
            this.labelMerkKendaraan.Text = "merkkendaraan";
            // 
            // labelPlatNomor
            // 
            this.labelPlatNomor.AutoSize = true;
            this.labelPlatNomor.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelPlatNomor.Location = new System.Drawing.Point(278, 65);
            this.labelPlatNomor.Name = "labelPlatNomor";
            this.labelPlatNomor.Size = new System.Drawing.Size(107, 28);
            this.labelPlatNomor.TabIndex = 44;
            this.labelPlatNomor.Text = "platnomor";
            // 
            // labelNamaDriver
            // 
            this.labelNamaDriver.AutoSize = true;
            this.labelNamaDriver.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelNamaDriver.Location = new System.Drawing.Point(278, 20);
            this.labelNamaDriver.Name = "labelNamaDriver";
            this.labelNamaDriver.Size = new System.Drawing.Size(114, 28);
            this.labelNamaDriver.TabIndex = 43;
            this.labelNamaDriver.Text = "namadriver";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Beige;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.labelMerk);
            this.panel2.Controls.Add(this.labelPlat);
            this.panel2.Controls.Add(this.labelNama);
            this.panel2.Controls.Add(this.comboBoxRatingDriver);
            this.panel2.Controls.Add(this.labelNamaDriver);
            this.panel2.Controls.Add(this.labelMerkKendaraan);
            this.panel2.Controls.Add(this.labelPlatNomor);
            this.panel2.Location = new System.Drawing.Point(46, 122);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(474, 202);
            this.panel2.TabIndex = 47;
            // 
            // labelMerk
            // 
            this.labelMerk.AutoSize = true;
            this.labelMerk.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelMerk.Location = new System.Drawing.Point(53, 110);
            this.labelMerk.Name = "labelMerk";
            this.labelMerk.Size = new System.Drawing.Size(179, 28);
            this.labelMerk.TabIndex = 48;
            this.labelMerk.Text = "Merk Kendaraan :";
            // 
            // labelPlat
            // 
            this.labelPlat.AutoSize = true;
            this.labelPlat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelPlat.Location = new System.Drawing.Point(100, 65);
            this.labelPlat.Name = "labelPlat";
            this.labelPlat.Size = new System.Drawing.Size(132, 28);
            this.labelPlat.TabIndex = 47;
            this.labelPlat.Text = "Plat Nomor :";
            this.labelPlat.Click += new System.EventHandler(this.label3_Click);
            // 
            // labelNama
            // 
            this.labelNama.AutoSize = true;
            this.labelNama.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelNama.Location = new System.Drawing.Point(88, 20);
            this.labelNama.Name = "labelNama";
            this.labelNama.Size = new System.Drawing.Size(144, 28);
            this.labelNama.TabIndex = 46;
            this.labelNama.Text = "Nama Driver :";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Khaki;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(46, 29);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(474, 73);
            this.label3.TabIndex = 78;
            this.label3.Text = "RATING";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(82, 142);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 28);
            this.label1.TabIndex = 50;
            this.label1.Text = "Rating Driver :";
            // 
            // FormBeriRating
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(555, 428);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.buttonReport);
            this.Controls.Add(this.buttonSelesai);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FormBeriRating";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormBeriRating";
            this.Load += new System.EventHandler(this.FormBeriRating_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button buttonSelesai;
        private System.Windows.Forms.ComboBox comboBoxRatingDriver;
        private System.Windows.Forms.Button buttonReport;
        private System.Windows.Forms.Label labelMerkKendaraan;
        private System.Windows.Forms.Label labelPlatNomor;
        private System.Windows.Forms.Label labelNamaDriver;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelPlat;
        private System.Windows.Forms.Label labelNama;
        private System.Windows.Forms.Label labelMerk;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
    }
}