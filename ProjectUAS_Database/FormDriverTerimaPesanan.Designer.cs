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
            this.label1 = new System.Windows.Forms.Label();
            this.labelDriver = new System.Windows.Forms.Label();
            this.dataGridViewPesanan = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPesanan)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(495, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "SELAMAT DATANG, ";
            // 
            // labelDriver
            // 
            this.labelDriver.AutoSize = true;
            this.labelDriver.Location = new System.Drawing.Point(636, 28);
            this.labelDriver.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDriver.Name = "labelDriver";
            this.labelDriver.Size = new System.Drawing.Size(61, 16);
            this.labelDriver.TabIndex = 1;
            this.labelDriver.Text = "KONTOL";
            // 
            // dataGridViewPesanan
            // 
            this.dataGridViewPesanan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPesanan.Location = new System.Drawing.Point(23, 77);
            this.dataGridViewPesanan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridViewPesanan.Name = "dataGridViewPesanan";
            this.dataGridViewPesanan.RowHeadersWidth = 82;
            this.dataGridViewPesanan.RowTemplate.Height = 33;
            this.dataGridViewPesanan.Size = new System.Drawing.Size(722, 253);
            this.dataGridViewPesanan.TabIndex = 2;
            this.dataGridViewPesanan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // FormDriverTerimaPesanan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(772, 501);
            this.Controls.Add(this.dataGridViewPesanan);
            this.Controls.Add(this.labelDriver);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FormDriverTerimaPesanan";
            this.Text = "FormDriverTerimaPesanan";
            this.Load += new System.EventHandler(this.FormDriverTerimaPesanan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPesanan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelDriver;
        private System.Windows.Forms.DataGridView dataGridViewPesanan;
    }
}