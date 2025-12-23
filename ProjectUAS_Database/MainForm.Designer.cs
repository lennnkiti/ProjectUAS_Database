namespace ProjectUAS_Database
{
    partial class MainForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonGassMon = new System.Windows.Forms.Button();
            this.buttonTopUp = new System.Windows.Forms.Button();
            this.buttonGassSend = new System.Windows.Forms.Button();
            this.buttonGassKan = new System.Windows.Forms.Button();
            this.buttonGassRide = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.labelSaldo = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(299, 375);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 21);
            this.label1.TabIndex = 2;
            this.label1.Text = "Gass-Ride";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(468, 375);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 21);
            this.label2.TabIndex = 3;
            this.label2.Text = "Gass-Kan";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(630, 375);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 21);
            this.label3.TabIndex = 5;
            this.label3.Text = "Gass-Send";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Window;
            this.panel1.Controls.Add(this.labelSaldo);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.buttonGassMon);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.buttonTopUp);
            this.panel1.Location = new System.Drawing.Point(268, 141);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(683, 97);
            this.panel1.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(562, 65);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 21);
            this.label4.TabIndex = 7;
            this.label4.Text = "Top Up";
            // 
            // buttonGassMon
            // 
            this.buttonGassMon.BackColor = System.Drawing.Color.SkyBlue;
            this.buttonGassMon.Image = global::ProjectUAS_Database.Properties.Resources.Gass_Mon;
            this.buttonGassMon.Location = new System.Drawing.Point(467, 12);
            this.buttonGassMon.Name = "buttonGassMon";
            this.buttonGassMon.Size = new System.Drawing.Size(50, 50);
            this.buttonGassMon.TabIndex = 10;
            this.buttonGassMon.UseVisualStyleBackColor = false;
            // 
            // buttonTopUp
            // 
            this.buttonTopUp.BackColor = System.Drawing.Color.SkyBlue;
            this.buttonTopUp.Image = global::ProjectUAS_Database.Properties.Resources.plus;
            this.buttonTopUp.Location = new System.Drawing.Point(567, 12);
            this.buttonTopUp.Name = "buttonTopUp";
            this.buttonTopUp.Size = new System.Drawing.Size(50, 50);
            this.buttonTopUp.TabIndex = 9;
            this.buttonTopUp.UseVisualStyleBackColor = false;
            // 
            // buttonGassSend
            // 
            this.buttonGassSend.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.buttonGassSend.Image = global::ProjectUAS_Database.Properties.Resources.package;
            this.buttonGassSend.Location = new System.Drawing.Point(623, 272);
            this.buttonGassSend.Name = "buttonGassSend";
            this.buttonGassSend.Size = new System.Drawing.Size(100, 100);
            this.buttonGassSend.TabIndex = 4;
            this.buttonGassSend.UseVisualStyleBackColor = false;
            // 
            // buttonGassKan
            // 
            this.buttonGassKan.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.buttonGassKan.Image = global::ProjectUAS_Database.Properties.Resources.cutlery;
            this.buttonGassKan.Location = new System.Drawing.Point(457, 272);
            this.buttonGassKan.Name = "buttonGassKan";
            this.buttonGassKan.Size = new System.Drawing.Size(100, 100);
            this.buttonGassKan.TabIndex = 1;
            this.buttonGassKan.UseVisualStyleBackColor = false;
            // 
            // buttonGassRide
            // 
            this.buttonGassRide.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.buttonGassRide.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonGassRide.Image = global::ProjectUAS_Database.Properties.Resources.scooter;
            this.buttonGassRide.Location = new System.Drawing.Point(291, 272);
            this.buttonGassRide.Name = "buttonGassRide";
            this.buttonGassRide.Size = new System.Drawing.Size(100, 100);
            this.buttonGassRide.TabIndex = 0;
            this.buttonGassRide.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(452, 65);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 21);
            this.label5.TabIndex = 11;
            this.label5.Text = "Gass-Mon";
            // 
            // labelSaldo
            // 
            this.labelSaldo.AutoSize = true;
            this.labelSaldo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSaldo.Location = new System.Drawing.Point(100, 25);
            this.labelSaldo.Name = "labelSaldo";
            this.labelSaldo.Size = new System.Drawing.Size(93, 21);
            this.labelSaldo.TabIndex = 12;
            this.labelSaldo.Text = "Rp. 150.000";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonGassSend);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonGassKan);
            this.Controls.Add(this.buttonGassRide);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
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
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonTopUp;
        private System.Windows.Forms.Button buttonGassMon;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labelSaldo;
    }
}