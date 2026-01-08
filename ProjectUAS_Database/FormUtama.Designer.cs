namespace ProjectUAS_Database
{
    partial class FormUtama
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
            System.Windows.Forms.PictureBox pictureBox1;
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.labelSaldo = new System.Windows.Forms.Label();
            this.labelPoin = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.buttonGassMon = new System.Windows.Forms.Button();
            this.buttonTopUp = new System.Windows.Forms.Button();
            this.labelHi = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.labelNama = new System.Windows.Forms.Label();
            this.buttonGassSend = new System.Windows.Forms.Button();
            this.buttonGassKan = new System.Windows.Forms.Button();
            this.buttonGassRide = new System.Windows.Forms.Button();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = global::ProjectUAS_Database.Properties.Resources.wallet;
            pictureBox1.Location = new System.Drawing.Point(28, 25);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(50, 50);
            pictureBox1.TabIndex = 14;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(424, 373);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 21);
            this.label1.TabIndex = 2;
            this.label1.Text = "Gass-Ride";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(592, 373);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 21);
            this.label2.TabIndex = 3;
            this.label2.Text = "Gass-Kan";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(752, 373);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 21);
            this.label3.TabIndex = 5;
            this.label3.Text = "Gass-Send";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(385, 65);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 21);
            this.label4.TabIndex = 7;
            this.label4.Text = "Top Up";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(275, 65);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 21);
            this.label5.TabIndex = 11;
            this.label5.Text = "Gass-Mon";
            // 
            // labelSaldo
            // 
            this.labelSaldo.AutoSize = true;
            this.labelSaldo.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSaldo.Location = new System.Drawing.Point(92, 22);
            this.labelSaldo.Name = "labelSaldo";
            this.labelSaldo.Size = new System.Drawing.Size(107, 25);
            this.labelSaldo.TabIndex = 12;
            this.labelSaldo.Text = "Rp150.000";
            // 
            // labelPoin
            // 
            this.labelPoin.AutoSize = true;
            this.labelPoin.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPoin.ForeColor = System.Drawing.Color.DodgerBlue;
            this.labelPoin.Location = new System.Drawing.Point(93, 54);
            this.labelPoin.Name = "labelPoin";
            this.labelPoin.Size = new System.Drawing.Size(76, 21);
            this.labelPoin.TabIndex = 15;
            this.labelPoin.Text = "120 Poins";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Window;
            this.panel1.Controls.Add(this.labelPoin);
            this.panel1.Controls.Add(pictureBox1);
            this.panel1.Controls.Add(this.labelSaldo);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.buttonGassMon);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.buttonTopUp);
            this.panel1.Location = new System.Drawing.Point(401, 140);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(463, 97);
            this.panel1.TabIndex = 11;
            // 
            // buttonGassMon
            // 
            this.buttonGassMon.BackColor = System.Drawing.Color.SkyBlue;
            this.buttonGassMon.Image = global::ProjectUAS_Database.Properties.Resources.Gass_Mon;
            this.buttonGassMon.Location = new System.Drawing.Point(290, 12);
            this.buttonGassMon.Name = "buttonGassMon";
            this.buttonGassMon.Size = new System.Drawing.Size(50, 50);
            this.buttonGassMon.TabIndex = 10;
            this.buttonGassMon.UseVisualStyleBackColor = false;
            this.buttonGassMon.Click += new System.EventHandler(this.buttonGassMon_Click);
            // 
            // buttonTopUp
            // 
            this.buttonTopUp.BackColor = System.Drawing.Color.SkyBlue;
            this.buttonTopUp.Image = global::ProjectUAS_Database.Properties.Resources.plus;
            this.buttonTopUp.Location = new System.Drawing.Point(390, 12);
            this.buttonTopUp.Name = "buttonTopUp";
            this.buttonTopUp.Size = new System.Drawing.Size(50, 50);
            this.buttonTopUp.TabIndex = 9;
            this.buttonTopUp.UseVisualStyleBackColor = false;
            this.buttonTopUp.Click += new System.EventHandler(this.buttonTopUp_Click);
            // 
            // labelHi
            // 
            this.labelHi.AutoSize = true;
            this.labelHi.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHi.Location = new System.Drawing.Point(8, 5);
            this.labelHi.Name = "labelHi";
            this.labelHi.Size = new System.Drawing.Size(30, 21);
            this.labelHi.TabIndex = 13;
            this.labelHi.Text = "Hi,";
            this.labelHi.Click += new System.EventHandler(this.labelHi_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Window;
            this.panel2.Controls.Add(this.labelNama);
            this.panel2.Controls.Add(this.labelHi);
            this.panel2.Location = new System.Drawing.Point(1110, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(142, 33);
            this.panel2.TabIndex = 14;
            // 
            // labelNama
            // 
            this.labelNama.AutoSize = true;
            this.labelNama.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNama.Location = new System.Drawing.Point(32, 5);
            this.labelNama.Name = "labelNama";
            this.labelNama.Size = new System.Drawing.Size(39, 21);
            this.labelNama.TabIndex = 14;
            this.labelNama.Text = "Han";
            // 
            // buttonGassSend
            // 
            this.buttonGassSend.BackColor = System.Drawing.Color.LightSkyBlue;
            this.buttonGassSend.Image = global::ProjectUAS_Database.Properties.Resources.package;
            this.buttonGassSend.Location = new System.Drawing.Point(745, 270);
            this.buttonGassSend.Name = "buttonGassSend";
            this.buttonGassSend.Size = new System.Drawing.Size(100, 100);
            this.buttonGassSend.TabIndex = 4;
            this.buttonGassSend.UseVisualStyleBackColor = false;
            this.buttonGassSend.Click += new System.EventHandler(this.buttonGassSend_Click);
            // 
            // buttonGassKan
            // 
            this.buttonGassKan.BackColor = System.Drawing.Color.LightSkyBlue;
            this.buttonGassKan.Image = global::ProjectUAS_Database.Properties.Resources.cutlery;
            this.buttonGassKan.Location = new System.Drawing.Point(580, 270);
            this.buttonGassKan.Name = "buttonGassKan";
            this.buttonGassKan.Size = new System.Drawing.Size(100, 100);
            this.buttonGassKan.TabIndex = 1;
            this.buttonGassKan.UseVisualStyleBackColor = false;
            this.buttonGassKan.Click += new System.EventHandler(this.buttonGassKan_Click);
            // 
            // buttonGassRide
            // 
            this.buttonGassRide.BackColor = System.Drawing.Color.LightSkyBlue;
            this.buttonGassRide.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonGassRide.Image = global::ProjectUAS_Database.Properties.Resources.scooter;
            this.buttonGassRide.Location = new System.Drawing.Point(415, 270);
            this.buttonGassRide.Name = "buttonGassRide";
            this.buttonGassRide.Size = new System.Drawing.Size(100, 100);
            this.buttonGassRide.TabIndex = 0;
            this.buttonGassRide.UseVisualStyleBackColor = false;
            this.buttonGassRide.Click += new System.EventHandler(this.buttonGassRide_Click);
            // 
            // FormUtama
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(962, 552);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonGassSend);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonGassKan);
            this.Controls.Add(this.buttonGassRide);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormUtama";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.FormUtama_Load);
            ((System.ComponentModel.ISupportInitialize)(pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonGassRide;
        private System.Windows.Forms.Button buttonGassKan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonGassSend;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonTopUp;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonGassMon;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labelSaldo;
        private System.Windows.Forms.Label labelPoin;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelHi;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelNama;
    }
}