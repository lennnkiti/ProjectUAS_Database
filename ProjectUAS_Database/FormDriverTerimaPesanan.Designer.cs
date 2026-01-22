namespace ProjectUAS_Database
{
    partial class FormDriverTerimaPesanan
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
            this.dataGridViewPesanan = new System.Windows.Forms.DataGridView();
            this.labelDriver = new System.Windows.Forms.Label();
            this.buttonKeluar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPesanan)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewPesanan
            // 
            this.dataGridViewPesanan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPesanan.Location = new System.Drawing.Point(34, 129);
            this.dataGridViewPesanan.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridViewPesanan.Name = "dataGridViewPesanan";
            this.dataGridViewPesanan.RowHeadersWidth = 82;
            this.dataGridViewPesanan.RowTemplate.Height = 33;
            this.dataGridViewPesanan.Size = new System.Drawing.Size(718, 253);
            this.dataGridViewPesanan.TabIndex = 2;
            this.dataGridViewPesanan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // labelDriver
            // 
            this.labelDriver.AutoSize = true;
            this.labelDriver.BackColor = System.Drawing.Color.Transparent;
            this.labelDriver.Font = new System.Drawing.Font("Times New Roman", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDriver.ForeColor = System.Drawing.Color.White;
            this.labelDriver.Location = new System.Drawing.Point(447, 52);
            this.labelDriver.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDriver.Name = "labelDriver";
            this.labelDriver.Size = new System.Drawing.Size(164, 57);
            this.labelDriver.TabIndex = 1;
            this.labelDriver.Text = "Driver";
            this.labelDriver.Click += new System.EventHandler(this.labelDriver_Click);
            // 
            // buttonKeluar
            // 
            this.buttonKeluar.BackColor = System.Drawing.Color.Khaki;
            this.buttonKeluar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonKeluar.ForeColor = System.Drawing.Color.Black;
            this.buttonKeluar.Location = new System.Drawing.Point(595, 402);
            this.buttonKeluar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonKeluar.Name = "buttonKeluar";
            this.buttonKeluar.Size = new System.Drawing.Size(157, 49);
            this.buttonKeluar.TabIndex = 85;
            this.buttonKeluar.Text = "EXIT";
            this.buttonKeluar.UseVisualStyleBackColor = false;
            this.buttonKeluar.Click += new System.EventHandler(this.buttonKeluar_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Khaki;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(34, 42);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(396, 67);
            this.label2.TabIndex = 86;
            this.label2.Text = "SELAMAT DATANG!";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormDriverTerimaPesanan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(788, 479);
            this.Controls.Add(this.buttonKeluar);
            this.Controls.Add(this.dataGridViewPesanan);
            this.Controls.Add(this.labelDriver);
            this.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormDriverTerimaPesanan";
            this.Text = "FormDriverTerimaPesanan";
            this.Load += new System.EventHandler(this.FormDriverTerimaPesanan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPesanan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridViewPesanan;
        private System.Windows.Forms.Label labelDriver;
        private System.Windows.Forms.Button buttonKeluar;
        private System.Windows.Forms.Label label2;
    }
}