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
            this.label12 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonSelesai = new System.Windows.Forms.Button();
            this.comboBoxRating = new System.Windows.Forms.ComboBox();
            this.buttonGassRide = new System.Windows.Forms.Button();
            this.buttonReport = new System.Windows.Forms.Button();
            this.labelMerkKendaraan = new System.Windows.Forms.Label();
            this.labelPlatNomor = new System.Windows.Forms.Label();
            this.labelNamaDriver = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(168, 295);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(190, 37);
            this.label12.TabIndex = 32;
            this.label12.Text = "Terima Kasih!";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(99, 62);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(321, 32);
            this.label2.TabIndex = 23;
            this.label2.Text = "Beri rating pada driver anda";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(185, 22);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 41);
            this.label1.TabIndex = 22;
            this.label1.Text = "RATING ";
            // 
            // buttonSelesai
            // 
            this.buttonSelesai.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSelesai.Location = new System.Drawing.Point(363, 363);
            this.buttonSelesai.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            this.comboBoxRating.Location = new System.Drawing.Point(177, 121);
            this.comboBoxRating.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxRating.Name = "comboBoxRating";
            this.comboBoxRating.Size = new System.Drawing.Size(160, 24);
            this.comboBoxRating.TabIndex = 37;
            // 
            // buttonGassRide
            // 
            this.buttonGassRide.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.buttonGassRide.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonGassRide.Image = global::ProjectUAS_Database.Properties.Resources.scooter;
            this.buttonGassRide.Location = new System.Drawing.Point(191, 160);
            this.buttonGassRide.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonGassRide.Name = "buttonGassRide";
            this.buttonGassRide.Size = new System.Drawing.Size(133, 123);
            this.buttonGassRide.TabIndex = 40;
            this.buttonGassRide.UseVisualStyleBackColor = false;
            // 
            // buttonReport
            // 
            this.buttonReport.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonReport.Location = new System.Drawing.Point(29, 363);
            this.buttonReport.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonReport.Name = "buttonReport";
            this.buttonReport.Size = new System.Drawing.Size(133, 43);
            this.buttonReport.TabIndex = 42;
            this.buttonReport.Text = "Report";
            this.buttonReport.UseVisualStyleBackColor = true;
            // 
            // labelMerkKendaraan
            // 
            this.labelMerkKendaraan.AutoSize = true;
            this.labelMerkKendaraan.Location = new System.Drawing.Point(43, 218);
            this.labelMerkKendaraan.Name = "labelMerkKendaraan";
            this.labelMerkKendaraan.Size = new System.Drawing.Size(102, 16);
            this.labelMerkKendaraan.TabIndex = 45;
            this.labelMerkKendaraan.Text = "merkkendaraan";
            // 
            // labelPlatNomor
            // 
            this.labelPlatNomor.AutoSize = true;
            this.labelPlatNomor.Location = new System.Drawing.Point(43, 187);
            this.labelPlatNomor.Name = "labelPlatNomor";
            this.labelPlatNomor.Size = new System.Drawing.Size(67, 16);
            this.labelPlatNomor.TabIndex = 44;
            this.labelPlatNomor.Text = "platnomor";
            // 
            // labelNamaDriver
            // 
            this.labelNamaDriver.AutoSize = true;
            this.labelNamaDriver.Location = new System.Drawing.Point(43, 151);
            this.labelNamaDriver.Name = "labelNamaDriver";
            this.labelNamaDriver.Size = new System.Drawing.Size(75, 16);
            this.labelNamaDriver.TabIndex = 43;
            this.labelNamaDriver.Text = "namadriver";
            // 
            // FormBeriRating
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.ClientSize = new System.Drawing.Size(512, 432);
            this.Controls.Add(this.labelMerkKendaraan);
            this.Controls.Add(this.labelPlatNomor);
            this.Controls.Add(this.labelNamaDriver);
            this.Controls.Add(this.buttonReport);
            this.Controls.Add(this.buttonGassRide);
            this.Controls.Add(this.comboBoxRating);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonSelesai);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "FormBeriRating";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormBeriRating";
            this.Load += new System.EventHandler(this.FormBeriRating_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonSelesai;
        private System.Windows.Forms.ComboBox comboBoxRating;
        private System.Windows.Forms.Button buttonGassRide;
        private System.Windows.Forms.Button buttonReport;
        private System.Windows.Forms.Label labelMerkKendaraan;
        private System.Windows.Forms.Label labelPlatNomor;
        private System.Windows.Forms.Label labelNamaDriver;
    }
}