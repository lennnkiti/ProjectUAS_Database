namespace ProjectUAS_Database
{
    partial class FormGassRideLanjut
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
            this.label8 = new System.Windows.Forms.Label();
            this.dateTimePickerJamJemput = new System.Windows.Forms.DateTimePicker();
            this.labelDriverWanita = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.checkBoxBukanWanita = new System.Windows.Forms.CheckBox();
            this.checkBoxWanita = new System.Windows.Forms.CheckBox();
            this.checkBoxTidakMotorBaru = new System.Windows.Forms.CheckBox();
            this.checkBoxMotorBaru = new System.Windows.Forms.CheckBox();
            this.comboBoxTitikJemput = new System.Windows.Forms.ComboBox();
            this.comboBoxTitikTujuan = new System.Windows.Forms.ComboBox();
            this.buttonKembali = new System.Windows.Forms.Button();
            this.buttonLanjut = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Beige;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(67, 27);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 28);
            this.label1.TabIndex = 22;
            this.label1.Text = "Titik Jemput    :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Beige;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(73, 71);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 28);
            this.label2.TabIndex = 23;
            this.label2.Text = "Titik Tujuan    :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Beige;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(72, 114);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(155, 28);
            this.label8.TabIndex = 26;
            this.label8.Text = "Jam Jemput    :";
            // 
            // dateTimePickerJamJemput
            // 
            this.dateTimePickerJamJemput.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dateTimePickerJamJemput.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.dateTimePickerJamJemput.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerJamJemput.Location = new System.Drawing.Point(238, 116);
            this.dateTimePickerJamJemput.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePickerJamJemput.Name = "dateTimePickerJamJemput";
            this.dateTimePickerJamJemput.ShowUpDown = true;
            this.dateTimePickerJamJemput.Size = new System.Drawing.Size(277, 27);
            this.dateTimePickerJamJemput.TabIndex = 28;
            this.dateTimePickerJamJemput.ValueChanged += new System.EventHandler(this.dateTimePickerJamJemput_ValueChanged);
            // 
            // labelDriverWanita
            // 
            this.labelDriverWanita.AutoSize = true;
            this.labelDriverWanita.BackColor = System.Drawing.Color.Beige;
            this.labelDriverWanita.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelDriverWanita.Location = new System.Drawing.Point(45, 223);
            this.labelDriverWanita.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelDriverWanita.Name = "labelDriverWanita";
            this.labelDriverWanita.Size = new System.Drawing.Size(182, 28);
            this.labelDriverWanita.TabIndex = 32;
            this.labelDriverWanita.Text = "Driver Wanita?    :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Beige;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label14.Location = new System.Drawing.Point(68, 180);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(159, 28);
            this.label14.TabIndex = 33;
            this.label14.Text = "Motor Baru?    :";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Beige;
            this.panel2.Controls.Add(this.checkBoxBukanWanita);
            this.panel2.Controls.Add(this.checkBoxWanita);
            this.panel2.Controls.Add(this.checkBoxTidakMotorBaru);
            this.panel2.Controls.Add(this.checkBoxMotorBaru);
            this.panel2.Controls.Add(this.comboBoxTitikJemput);
            this.panel2.Controls.Add(this.comboBoxTitikTujuan);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.dateTimePickerJamJemput);
            this.panel2.Controls.Add(this.labelDriverWanita);
            this.panel2.Location = new System.Drawing.Point(34, 122);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(573, 292);
            this.panel2.TabIndex = 36;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // checkBoxBukanWanita
            // 
            this.checkBoxBukanWanita.AutoSize = true;
            this.checkBoxBukanWanita.BackColor = System.Drawing.Color.Beige;
            this.checkBoxBukanWanita.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.checkBoxBukanWanita.Location = new System.Drawing.Point(394, 222);
            this.checkBoxBukanWanita.Margin = new System.Windows.Forms.Padding(2);
            this.checkBoxBukanWanita.Name = "checkBoxBukanWanita";
            this.checkBoxBukanWanita.Size = new System.Drawing.Size(83, 32);
            this.checkBoxBukanWanita.TabIndex = 44;
            this.checkBoxBukanWanita.Text = "Tidak";
            this.checkBoxBukanWanita.UseVisualStyleBackColor = false;
            this.checkBoxBukanWanita.CheckedChanged += new System.EventHandler(this.checkBoxBukanWanita_CheckedChanged);
            // 
            // checkBoxWanita
            // 
            this.checkBoxWanita.AutoSize = true;
            this.checkBoxWanita.BackColor = System.Drawing.Color.Beige;
            this.checkBoxWanita.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.checkBoxWanita.Location = new System.Drawing.Point(284, 222);
            this.checkBoxWanita.Margin = new System.Windows.Forms.Padding(2);
            this.checkBoxWanita.Name = "checkBoxWanita";
            this.checkBoxWanita.Size = new System.Drawing.Size(60, 32);
            this.checkBoxWanita.TabIndex = 43;
            this.checkBoxWanita.Text = "Iya";
            this.checkBoxWanita.UseVisualStyleBackColor = false;
            this.checkBoxWanita.CheckedChanged += new System.EventHandler(this.checkBoxWanita_CheckedChanged);
            // 
            // checkBoxTidakMotorBaru
            // 
            this.checkBoxTidakMotorBaru.AutoSize = true;
            this.checkBoxTidakMotorBaru.BackColor = System.Drawing.Color.Beige;
            this.checkBoxTidakMotorBaru.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.checkBoxTidakMotorBaru.Location = new System.Drawing.Point(394, 179);
            this.checkBoxTidakMotorBaru.Margin = new System.Windows.Forms.Padding(2);
            this.checkBoxTidakMotorBaru.Name = "checkBoxTidakMotorBaru";
            this.checkBoxTidakMotorBaru.Size = new System.Drawing.Size(83, 32);
            this.checkBoxTidakMotorBaru.TabIndex = 42;
            this.checkBoxTidakMotorBaru.Text = "Tidak";
            this.checkBoxTidakMotorBaru.UseVisualStyleBackColor = false;
            this.checkBoxTidakMotorBaru.CheckedChanged += new System.EventHandler(this.checkBoxTidakMotorBaru_CheckedChanged);
            // 
            // checkBoxMotorBaru
            // 
            this.checkBoxMotorBaru.AutoSize = true;
            this.checkBoxMotorBaru.BackColor = System.Drawing.Color.Beige;
            this.checkBoxMotorBaru.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.checkBoxMotorBaru.Location = new System.Drawing.Point(284, 179);
            this.checkBoxMotorBaru.Margin = new System.Windows.Forms.Padding(2);
            this.checkBoxMotorBaru.Name = "checkBoxMotorBaru";
            this.checkBoxMotorBaru.Size = new System.Drawing.Size(60, 32);
            this.checkBoxMotorBaru.TabIndex = 41;
            this.checkBoxMotorBaru.Text = "Iya";
            this.checkBoxMotorBaru.UseVisualStyleBackColor = false;
            this.checkBoxMotorBaru.CheckedChanged += new System.EventHandler(this.checkBoxMotorBaru_CheckedChanged);
            // 
            // comboBoxTitikJemput
            // 
            this.comboBoxTitikJemput.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.comboBoxTitikJemput.FormattingEnabled = true;
            this.comboBoxTitikJemput.Location = new System.Drawing.Point(239, 31);
            this.comboBoxTitikJemput.Name = "comboBoxTitikJemput";
            this.comboBoxTitikJemput.Size = new System.Drawing.Size(277, 28);
            this.comboBoxTitikJemput.TabIndex = 38;
            // 
            // comboBoxTitikTujuan
            // 
            this.comboBoxTitikTujuan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.comboBoxTitikTujuan.FormattingEnabled = true;
            this.comboBoxTitikTujuan.Location = new System.Drawing.Point(238, 75);
            this.comboBoxTitikTujuan.Name = "comboBoxTitikTujuan";
            this.comboBoxTitikTujuan.Size = new System.Drawing.Size(277, 28);
            this.comboBoxTitikTujuan.TabIndex = 37;
            // 
            // buttonKembali
            // 
            this.buttonKembali.BackColor = System.Drawing.Color.Khaki;
            this.buttonKembali.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonKembali.Location = new System.Drawing.Point(34, 438);
            this.buttonKembali.Margin = new System.Windows.Forms.Padding(4);
            this.buttonKembali.Name = "buttonKembali";
            this.buttonKembali.Size = new System.Drawing.Size(133, 43);
            this.buttonKembali.TabIndex = 36;
            this.buttonKembali.Text = "Back";
            this.buttonKembali.UseVisualStyleBackColor = false;
            this.buttonKembali.Click += new System.EventHandler(this.buttonKembali_Click);
            // 
            // buttonLanjut
            // 
            this.buttonLanjut.BackColor = System.Drawing.Color.Khaki;
            this.buttonLanjut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonLanjut.Location = new System.Drawing.Point(474, 438);
            this.buttonLanjut.Margin = new System.Windows.Forms.Padding(4);
            this.buttonLanjut.Name = "buttonLanjut";
            this.buttonLanjut.Size = new System.Drawing.Size(133, 43);
            this.buttonLanjut.TabIndex = 35;
            this.buttonLanjut.Text = "Next";
            this.buttonLanjut.UseVisualStyleBackColor = false;
            this.buttonLanjut.Click += new System.EventHandler(this.buttonLanjut_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Khaki;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(34, 29);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(573, 66);
            this.panel1.TabIndex = 66;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Khaki;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(28, 17);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(517, 32);
            this.label3.TabIndex = 23;
            this.label3.Text = "WHERE DO YOU WANNA GO TODAY?";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormGassRideLanjut
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(644, 506);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.buttonLanjut);
            this.Controls.Add(this.buttonKembali);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FormGassRideLanjut";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormGassRideLanjut";
            this.Load += new System.EventHandler(this.FormGassRideLanjut_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dateTimePickerJamJemput;
        private System.Windows.Forms.Label labelDriverWanita;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button buttonLanjut;
        private System.Windows.Forms.Button buttonKembali;
        private System.Windows.Forms.ComboBox comboBoxTitikJemput;
        private System.Windows.Forms.ComboBox comboBoxTitikTujuan;
        private System.Windows.Forms.CheckBox checkBoxTidakMotorBaru;
        private System.Windows.Forms.CheckBox checkBoxMotorBaru;
        private System.Windows.Forms.CheckBox checkBoxBukanWanita;
        private System.Windows.Forms.CheckBox checkBoxWanita;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
    }
}