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
            this.buttonCheckout = new System.Windows.Forms.Button();
            this.comboBoxTitikAntar = new System.Windows.Forms.ComboBox();
            this.dateTimePickerJamJemput = new System.Windows.Forms.DateTimePicker();
            this.labelNamaTenan = new System.Windows.Forms.Label();
            this.buttonKeluar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownJumlah)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMenu
            // 
            this.dgvMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMenu.Location = new System.Drawing.Point(38, 174);
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.ReadOnly = true;
            this.dgvMenu.RowHeadersWidth = 51;
            this.dgvMenu.RowTemplate.Height = 24;
            this.dgvMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenu.Size = new System.Drawing.Size(470, 159);
            this.dgvMenu.TabIndex = 0;
            this.dgvMenu.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMenu_CellContentClick);
            // 
            // numericUpDownJumlah
            // 
            this.numericUpDownJumlah.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.numericUpDownJumlah.Location = new System.Drawing.Point(38, 351);
            this.numericUpDownJumlah.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.numericUpDownJumlah.Name = "numericUpDownJumlah";
            this.numericUpDownJumlah.Size = new System.Drawing.Size(304, 36);
            this.numericUpDownJumlah.TabIndex = 6;
            this.numericUpDownJumlah.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dgvKeranjang
            // 
            this.dgvKeranjang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKeranjang.Location = new System.Drawing.Point(38, 406);
            this.dgvKeranjang.Name = "dgvKeranjang";
            this.dgvKeranjang.RowHeadersWidth = 51;
            this.dgvKeranjang.RowTemplate.Height = 24;
            this.dgvKeranjang.Size = new System.Drawing.Size(470, 186);
            this.dgvKeranjang.TabIndex = 7;
            // 
            // buttonTambah
            // 
            this.buttonTambah.BackColor = System.Drawing.Color.Khaki;
            this.buttonTambah.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonTambah.Location = new System.Drawing.Point(367, 351);
            this.buttonTambah.Name = "buttonTambah";
            this.buttonTambah.Size = new System.Drawing.Size(141, 36);
            this.buttonTambah.TabIndex = 8;
            this.buttonTambah.Text = "Add";
            this.buttonTambah.UseVisualStyleBackColor = false;
            this.buttonTambah.Click += new System.EventHandler(this.buttonTambah_Click);
            // 
            // buttonCheckout
            // 
            this.buttonCheckout.BackColor = System.Drawing.Color.Khaki;
            this.buttonCheckout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonCheckout.Location = new System.Drawing.Point(283, 608);
            this.buttonCheckout.Name = "buttonCheckout";
            this.buttonCheckout.Size = new System.Drawing.Size(225, 48);
            this.buttonCheckout.TabIndex = 70;
            this.buttonCheckout.Text = "Checkout";
            this.buttonCheckout.UseVisualStyleBackColor = false;
            this.buttonCheckout.Click += new System.EventHandler(this.buttonCheckout_Click);
            // 
            // comboBoxTitikAntar
            // 
            this.comboBoxTitikAntar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.comboBoxTitikAntar.FormattingEnabled = true;
            this.comboBoxTitikAntar.Location = new System.Drawing.Point(268, 128);
            this.comboBoxTitikAntar.Name = "comboBoxTitikAntar";
            this.comboBoxTitikAntar.Size = new System.Drawing.Size(240, 28);
            this.comboBoxTitikAntar.TabIndex = 71;
            // 
            // dateTimePickerJamJemput
            // 
            this.dateTimePickerJamJemput.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dateTimePickerJamJemput.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.dateTimePickerJamJemput.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerJamJemput.Location = new System.Drawing.Point(38, 126);
            this.dateTimePickerJamJemput.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePickerJamJemput.Name = "dateTimePickerJamJemput";
            this.dateTimePickerJamJemput.ShowUpDown = true;
            this.dateTimePickerJamJemput.Size = new System.Drawing.Size(209, 27);
            this.dateTimePickerJamJemput.TabIndex = 72;
            // 
            // labelNamaTenan
            // 
            this.labelNamaTenan.BackColor = System.Drawing.Color.Khaki;
            this.labelNamaTenan.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.labelNamaTenan.ForeColor = System.Drawing.Color.Black;
            this.labelNamaTenan.Location = new System.Drawing.Point(38, 34);
            this.labelNamaTenan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNamaTenan.Name = "labelNamaTenan";
            this.labelNamaTenan.Size = new System.Drawing.Size(470, 73);
            this.labelNamaTenan.TabIndex = 78;
            this.labelNamaTenan.Text = "NAMA TENAN";
            this.labelNamaTenan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonKeluar
            // 
            this.buttonKeluar.BackColor = System.Drawing.Color.Khaki;
            this.buttonKeluar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonKeluar.ForeColor = System.Drawing.Color.Black;
            this.buttonKeluar.Location = new System.Drawing.Point(38, 608);
            this.buttonKeluar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonKeluar.Name = "buttonKeluar";
            this.buttonKeluar.Size = new System.Drawing.Size(225, 48);
            this.buttonKeluar.TabIndex = 87;
            this.buttonKeluar.Text = "Back";
            this.buttonKeluar.UseVisualStyleBackColor = false;
            this.buttonKeluar.Click += new System.EventHandler(this.buttonKeluar_Click);
            // 
            // FormKonfirmasiGassKan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(548, 717);
            this.Controls.Add(this.buttonKeluar);
            this.Controls.Add(this.labelNamaTenan);
            this.Controls.Add(this.dateTimePickerJamJemput);
            this.Controls.Add(this.comboBoxTitikAntar);
            this.Controls.Add(this.buttonCheckout);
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
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMenu;
        private System.Windows.Forms.NumericUpDown numericUpDownJumlah;
        private System.Windows.Forms.DataGridView dgvKeranjang;
        private System.Windows.Forms.Button buttonTambah;
        private System.Windows.Forms.Button buttonCheckout;
        private System.Windows.Forms.ComboBox comboBoxTitikAntar;
        private System.Windows.Forms.DateTimePicker dateTimePickerJamJemput;
        private System.Windows.Forms.Label labelNamaTenan;
        private System.Windows.Forms.Button buttonKeluar;
    }
}