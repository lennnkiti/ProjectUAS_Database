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
            this.label2 = new System.Windows.Forms.Label();
            this.buttonSelesai = new System.Windows.Forms.Button();
            this.comboBoxRating = new System.Windows.Forms.ComboBox();
            this.buttonReport = new System.Windows.Forms.Button();
            this.labelMerkKendaraan = new System.Windows.Forms.Label();
            this.labelPlatNomor = new System.Windows.Forms.Label();
            this.labelNamaDriver = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.labelNama = new System.Windows.Forms.Label();
            this.labelPlat = new System.Windows.Forms.Label();
            this.labelMerk = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Khaki;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(57, 17);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(321, 32);
            this.label2.TabIndex = 23;
            this.label2.Text = "Beri rating pada driver anda";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonSelesai
            // 
            this.buttonSelesai.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSelesai.Location = new System.Drawing.Point(346, 352);
            this.buttonSelesai.Margin = new System.Windows.Forms.Padding(4);
            this.buttonSelesai.Name = "buttonSelesai";
            this.buttonSelesai.Size = new System.Drawing.Size(133, 43);
            this.buttonSelesai.TabIndex = 36;
            this.buttonSelesai.Text = "Selesai";
            this.buttonSelesai.UseVisualStyleBackColor = true;
            this.buttonSelesai.Click += new System.EventHandler(this.buttonSelesai_Click);
            // 
            // comboBoxRating
            // 
            this.comboBoxRating.FormattingEnabled = true;
            this.comboBoxRating.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.comboBoxRating.Location = new System.Drawing.Point(28, 156);
            this.comboBoxRating.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxRating.Name = "comboBoxRating";
            this.comboBoxRating.Size = new System.Drawing.Size(383, 24);
            this.comboBoxRating.TabIndex = 37;
            // 
            // buttonReport
            // 
            this.buttonReport.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonReport.Location = new System.Drawing.Point(46, 352);
            this.buttonReport.Margin = new System.Windows.Forms.Padding(4);
            this.buttonReport.Name = "buttonReport";
            this.buttonReport.Size = new System.Drawing.Size(133, 43);
            this.buttonReport.TabIndex = 42;
            this.buttonReport.Text = "Report";
            this.buttonReport.UseVisualStyleBackColor = true;
            // 
            // labelMerkKendaraan
            // 
            this.labelMerkKendaraan.AutoSize = true;
            this.labelMerkKendaraan.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMerkKendaraan.Location = new System.Drawing.Point(231, 110);
            this.labelMerkKendaraan.Name = "labelMerkKendaraan";
            this.labelMerkKendaraan.Size = new System.Drawing.Size(180, 29);
            this.labelMerkKendaraan.TabIndex = 45;
            this.labelMerkKendaraan.Text = "merkkendaraan";
            // 
            // labelPlatNomor
            // 
            this.labelPlatNomor.AutoSize = true;
            this.labelPlatNomor.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlatNomor.Location = new System.Drawing.Point(231, 64);
            this.labelPlatNomor.Name = "labelPlatNomor";
            this.labelPlatNomor.Size = new System.Drawing.Size(121, 29);
            this.labelPlatNomor.TabIndex = 44;
            this.labelPlatNomor.Text = "platnomor";
            // 
            // labelNamaDriver
            // 
            this.labelNamaDriver.AutoSize = true;
            this.labelNamaDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNamaDriver.Location = new System.Drawing.Point(231, 19);
            this.labelNamaDriver.Name = "labelNamaDriver";
            this.labelNamaDriver.Size = new System.Drawing.Size(133, 29);
            this.labelNamaDriver.TabIndex = 43;
            this.labelNamaDriver.Text = "namadriver";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Khaki;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(46, 31);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(433, 67);
            this.panel1.TabIndex = 46;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Beige;
            this.panel2.Controls.Add(this.labelMerk);
            this.panel2.Controls.Add(this.labelPlat);
            this.panel2.Controls.Add(this.labelNama);
            this.panel2.Controls.Add(this.comboBoxRating);
            this.panel2.Controls.Add(this.labelNamaDriver);
            this.panel2.Controls.Add(this.labelMerkKendaraan);
            this.panel2.Controls.Add(this.labelPlatNomor);
            this.panel2.Location = new System.Drawing.Point(46, 122);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(433, 202);
            this.panel2.TabIndex = 47;
            // 
            // labelNama
            // 
            this.labelNama.AutoSize = true;
            this.labelNama.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNama.Location = new System.Drawing.Point(23, 19);
            this.labelNama.Name = "labelNama";
            this.labelNama.Size = new System.Drawing.Size(159, 29);
            this.labelNama.TabIndex = 46;
            this.labelNama.Text = "Nama Driver :";
            // 
            // labelPlat
            // 
            this.labelPlat.AutoSize = true;
            this.labelPlat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlat.Location = new System.Drawing.Point(23, 64);
            this.labelPlat.Name = "labelPlat";
            this.labelPlat.Size = new System.Drawing.Size(146, 29);
            this.labelPlat.TabIndex = 47;
            this.labelPlat.Text = "Plat Nomor :";
            this.labelPlat.Click += new System.EventHandler(this.label3_Click);
            // 
            // labelMerk
            // 
            this.labelMerk.AutoSize = true;
            this.labelMerk.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMerk.Location = new System.Drawing.Point(23, 110);
            this.labelMerk.Name = "labelMerk";
            this.labelMerk.Size = new System.Drawing.Size(202, 29);
            this.labelMerk.TabIndex = 48;
            this.labelMerk.Text = "Merk Kendaraan :";
            // 
            // FormBeriRating
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(527, 438);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.buttonReport);
            this.Controls.Add(this.buttonSelesai);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FormBeriRating";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormBeriRating";
            this.Load += new System.EventHandler(this.FormBeriRating_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonSelesai;
        private System.Windows.Forms.ComboBox comboBoxRating;
        private System.Windows.Forms.Button buttonReport;
        private System.Windows.Forms.Label labelMerkKendaraan;
        private System.Windows.Forms.Label labelPlatNomor;
        private System.Windows.Forms.Label labelNamaDriver;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelPlat;
        private System.Windows.Forms.Label labelNama;
        private System.Windows.Forms.Label labelMerk;
    }
}