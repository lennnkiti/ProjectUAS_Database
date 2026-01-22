namespace ProjectUAS_Database
{
    partial class FormTarikHonorDriver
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
            this.labelNamaDriver = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.numericUpDownNominalTarik = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePickerTarik = new System.Windows.Forms.DateTimePicker();
            this.labelSaldoDriver = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonTarik = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownNominalTarik)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(16, 11);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Halo! ";
            // 
            // labelNamaDriver
            // 
            this.labelNamaDriver.AutoSize = true;
            this.labelNamaDriver.BackColor = System.Drawing.Color.DarkSlateGray;
            this.labelNamaDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNamaDriver.ForeColor = System.Drawing.Color.White;
            this.labelNamaDriver.Location = new System.Drawing.Point(105, 11);
            this.labelNamaDriver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNamaDriver.Name = "labelNamaDriver";
            this.labelNamaDriver.Size = new System.Drawing.Size(59, 29);
            this.labelNamaDriver.TabIndex = 1;
            this.labelNamaDriver.Text = "Han";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Beige;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.numericUpDownNominalTarik);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dateTimePickerTarik);
            this.panel1.Controls.Add(this.labelSaldoDriver);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(21, 53);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(491, 151);
            this.panel1.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(83, 103);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(180, 28);
            this.label4.TabIndex = 5;
            this.label4.Text = "Nominal Tarik    : ";
            // 
            // numericUpDownNominalTarik
            // 
            this.numericUpDownNominalTarik.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.numericUpDownNominalTarik.Location = new System.Drawing.Point(292, 109);
            this.numericUpDownNominalTarik.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numericUpDownNominalTarik.Maximum = new decimal(new int[] {
            -1981284352,
            -1966660860,
            0,
            0});
            this.numericUpDownNominalTarik.Name = "numericUpDownNominalTarik";
            this.numericUpDownNominalTarik.Size = new System.Drawing.Size(159, 27);
            this.numericUpDownNominalTarik.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(71, 59);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(192, 28);
            this.label3.TabIndex = 3;
            this.label3.Text = "Ditarik Tanggal    : ";
            // 
            // dateTimePickerTarik
            // 
            this.dateTimePickerTarik.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.dateTimePickerTarik.Location = new System.Drawing.Point(292, 61);
            this.dateTimePickerTarik.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dateTimePickerTarik.Name = "dateTimePickerTarik";
            this.dateTimePickerTarik.Size = new System.Drawing.Size(157, 27);
            this.dateTimePickerTarik.TabIndex = 2;
            // 
            // labelSaldoDriver
            // 
            this.labelSaldoDriver.AutoSize = true;
            this.labelSaldoDriver.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.labelSaldoDriver.Location = new System.Drawing.Point(287, 12);
            this.labelSaldoDriver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSaldoDriver.Name = "labelSaldoDriver";
            this.labelSaldoDriver.Size = new System.Drawing.Size(112, 28);
            this.labelSaldoDriver.TabIndex = 1;
            this.labelSaldoDriver.Text = "ValueSaldo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(13, 12);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(250, 28);
            this.label2.TabIndex = 0;
            this.label2.Text = "Saldo Anda di system    : ";
            // 
            // buttonTarik
            // 
            this.buttonTarik.BackColor = System.Drawing.Color.Khaki;
            this.buttonTarik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonTarik.Location = new System.Drawing.Point(337, 225);
            this.buttonTarik.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonTarik.Name = "buttonTarik";
            this.buttonTarik.Size = new System.Drawing.Size(175, 44);
            this.buttonTarik.TabIndex = 3;
            this.buttonTarik.Text = "Tarik";
            this.buttonTarik.UseVisualStyleBackColor = false;
            this.buttonTarik.Click += new System.EventHandler(this.buttonTarik_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.BackColor = System.Drawing.Color.Khaki;
            this.buttonClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonClose.Location = new System.Drawing.Point(21, 225);
            this.buttonClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(175, 44);
            this.buttonClose.TabIndex = 4;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = false;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // FormTarikHonorDriver
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(529, 284);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonTarik);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.labelNamaDriver);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormTarikHonorDriver";
            this.Text = "FormTarikHonorDriver";
            this.Load += new System.EventHandler(this.FormTarikHonorDriver_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownNominalTarik)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelNamaDriver;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePickerTarik;
        private System.Windows.Forms.Label labelSaldoDriver;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonTarik;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericUpDownNominalTarik;
    }
}