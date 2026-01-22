namespace ProjectUAS_Database
{
    partial class FormKonfirmasiGassKan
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
            this.dgvMenu = new System.Windows.Forms.DataGridView();
            this.numericUpDownJumlah = new System.Windows.Forms.NumericUpDown();
            this.dgvKeranjang = new System.Windows.Forms.DataGridView();
            this.buttonTambah = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelNamaTenan = new System.Windows.Forms.Label();
            this.buttonCheckout = new System.Windows.Forms.Button();
            this.comboBoxTitikAntar = new System.Windows.Forms.ComboBox();
            this.dateTimePickerJamJemput = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownJumlah)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvMenu
            // 
            this.dgvMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMenu.Location = new System.Drawing.Point(32, 46);
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.ReadOnly = true;
            this.dgvMenu.RowHeadersWidth = 51;
            this.dgvMenu.RowTemplate.Height = 24;
            this.dgvMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenu.Size = new System.Drawing.Size(461, 240);
            this.dgvMenu.TabIndex = 0;
            // 
            // numericUpDownJumlah
            // 
            this.numericUpDownJumlah.Location = new System.Drawing.Point(32, 322);
            this.numericUpDownJumlah.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.numericUpDownJumlah.Name = "numericUpDownJumlah";
            this.numericUpDownJumlah.Size = new System.Drawing.Size(461, 22);
            this.numericUpDownJumlah.TabIndex = 6;
            // 
            // dgvKeranjang
            // 
            this.dgvKeranjang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKeranjang.Location = new System.Drawing.Point(32, 365);
            this.dgvKeranjang.Name = "dgvKeranjang";
            this.dgvKeranjang.RowHeadersWidth = 51;
            this.dgvKeranjang.RowTemplate.Height = 24;
            this.dgvKeranjang.Size = new System.Drawing.Size(461, 240);
            this.dgvKeranjang.TabIndex = 7;
            // 
            // buttonTambah
            // 
            this.buttonTambah.Location = new System.Drawing.Point(594, 501);
            this.buttonTambah.Name = "buttonTambah";
            this.buttonTambah.Size = new System.Drawing.Size(205, 104);
            this.buttonTambah.TabIndex = 8;
            this.buttonTambah.Text = "tambah";
            this.buttonTambah.UseVisualStyleBackColor = true;
            this.buttonTambah.Click += new System.EventHandler(this.buttonTambah_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Khaki;
            this.panel1.Controls.Add(this.labelNamaTenan);
            this.panel1.Location = new System.Drawing.Point(391, 13);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(600, 76);
            this.panel1.TabIndex = 69;
            // 
            // labelNamaTenan
            // 
            this.labelNamaTenan.AutoSize = true;
            this.labelNamaTenan.BackColor = System.Drawing.Color.Khaki;
            this.labelNamaTenan.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNamaTenan.Location = new System.Drawing.Point(223, 18);
            this.labelNamaTenan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNamaTenan.Name = "labelNamaTenan";
            this.labelNamaTenan.Size = new System.Drawing.Size(224, 41);
            this.labelNamaTenan.TabIndex = 65;
            this.labelNamaTenan.Text = "NAMA TENAN";
            // 
            // buttonCheckout
            // 
            this.buttonCheckout.Location = new System.Drawing.Point(847, 501);
            this.buttonCheckout.Name = "buttonCheckout";
            this.buttonCheckout.Size = new System.Drawing.Size(205, 104);
            this.buttonCheckout.TabIndex = 70;
            this.buttonCheckout.Text = "checkout";
            this.buttonCheckout.UseVisualStyleBackColor = true;
            this.buttonCheckout.Click += new System.EventHandler(this.buttonCheckout_Click);
            // 
            // comboBoxTitikAntar
            // 
            this.comboBoxTitikAntar.FormattingEnabled = true;
            this.comboBoxTitikAntar.Location = new System.Drawing.Point(628, 183);
            this.comboBoxTitikAntar.Name = "comboBoxTitikAntar";
            this.comboBoxTitikAntar.Size = new System.Drawing.Size(233, 24);
            this.comboBoxTitikAntar.TabIndex = 71;
            // 
            // dateTimePickerJamJemput
            // 
            this.dateTimePickerJamJemput.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dateTimePickerJamJemput.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerJamJemput.Location = new System.Drawing.Point(628, 245);
            this.dateTimePickerJamJemput.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePickerJamJemput.Name = "dateTimePickerJamJemput";
            this.dateTimePickerJamJemput.ShowUpDown = true;
            this.dateTimePickerJamJemput.Size = new System.Drawing.Size(277, 22);
            this.dateTimePickerJamJemput.TabIndex = 72;
            // 
            // FormKonfirmasiGassKan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1404, 864);
            this.Controls.Add(this.dateTimePickerJamJemput);
            this.Controls.Add(this.comboBoxTitikAntar);
            this.Controls.Add(this.buttonCheckout);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.buttonTambah);
            this.Controls.Add(this.dgvKeranjang);
            this.Controls.Add(this.numericUpDownJumlah);
            this.Controls.Add(this.dgvMenu);
            this.Name = "FormKonfirmasiGassKan";
            this.Text = "FormGassKanCari";
            this.Load += new System.EventHandler(this.FormKonfirmasiGassKan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownJumlah)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMenu;
        private System.Windows.Forms.NumericUpDown numericUpDownJumlah;
        private System.Windows.Forms.DataGridView dgvKeranjang;
        private System.Windows.Forms.Button buttonTambah;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelNamaTenan;
        private System.Windows.Forms.Button buttonCheckout;
        private System.Windows.Forms.ComboBox comboBoxTitikAntar;
        private System.Windows.Forms.DateTimePicker dateTimePickerJamJemput;
    }
}