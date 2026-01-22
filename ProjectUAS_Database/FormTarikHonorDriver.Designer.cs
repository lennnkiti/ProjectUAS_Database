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
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Halo! ";
            // 
            // labelNamaDriver
            // 
            this.labelNamaDriver.AutoSize = true;
            this.labelNamaDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNamaDriver.Location = new System.Drawing.Point(83, 9);
            this.labelNamaDriver.Name = "labelNamaDriver";
            this.labelNamaDriver.Size = new System.Drawing.Size(48, 24);
            this.labelNamaDriver.TabIndex = 1;
            this.labelNamaDriver.Text = "Han";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.numericUpDownNominalTarik);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dateTimePickerTarik);
            this.panel1.Controls.Add(this.labelSaldoDriver);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(16, 54);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(368, 123);
            this.panel1.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 88);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "Nominal Tarik:";
            // 
            // numericUpDownNominalTarik
            // 
            this.numericUpDownNominalTarik.Location = new System.Drawing.Point(156, 88);
            this.numericUpDownNominalTarik.Maximum = new decimal(new int[] {
            -1981284352,
            -1966660860,
            0,
            0});
            this.numericUpDownNominalTarik.Name = "numericUpDownNominalTarik";
            this.numericUpDownNominalTarik.Size = new System.Drawing.Size(200, 20);
            this.numericUpDownNominalTarik.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Ditarik Tanggal: ";
            // 
            // dateTimePickerTarik
            // 
            this.dateTimePickerTarik.Location = new System.Drawing.Point(156, 49);
            this.dateTimePickerTarik.Name = "dateTimePickerTarik";
            this.dateTimePickerTarik.Size = new System.Drawing.Size(200, 20);
            this.dateTimePickerTarik.TabIndex = 2;
            // 
            // labelSaldoDriver
            // 
            this.labelSaldoDriver.AutoSize = true;
            this.labelSaldoDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSaldoDriver.Location = new System.Drawing.Point(201, 10);
            this.labelSaldoDriver.Name = "labelSaldoDriver";
            this.labelSaldoDriver.Size = new System.Drawing.Size(91, 20);
            this.labelSaldoDriver.TabIndex = 1;
            this.labelSaldoDriver.Text = "ValueSaldo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(185, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Saldo anda di system:";
            // 
            // buttonTarik
            // 
            this.buttonTarik.Location = new System.Drawing.Point(253, 183);
            this.buttonTarik.Name = "buttonTarik";
            this.buttonTarik.Size = new System.Drawing.Size(131, 36);
            this.buttonTarik.TabIndex = 3;
            this.buttonTarik.Text = "Tarik";
            this.buttonTarik.UseVisualStyleBackColor = true;
            this.buttonTarik.Click += new System.EventHandler(this.buttonTarik_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(16, 183);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(131, 36);
            this.buttonClose.TabIndex = 4;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // FormTarikHonorDriver
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(397, 231);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonTarik);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.labelNamaDriver);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2);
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