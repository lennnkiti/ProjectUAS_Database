namespace ProjectUAS_Database
{
    partial class FormRekapTransaksiUser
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
            this.dgvRekapGassMon = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRekapGassMon)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvRekapGassMon
            // 
            this.dgvRekapGassMon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRekapGassMon.Location = new System.Drawing.Point(218, 202);
            this.dgvRekapGassMon.Name = "dgvRekapGassMon";
            this.dgvRekapGassMon.RowHeadersWidth = 51;
            this.dgvRekapGassMon.RowTemplate.Height = 24;
            this.dgvRekapGassMon.Size = new System.Drawing.Size(616, 264);
            this.dgvRekapGassMon.TabIndex = 0;
            this.dgvRekapGassMon.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRekapGassMon_CellContentClick);
            // 
            // FormRekapTransaksiUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1292, 662);
            this.Controls.Add(this.dgvRekapGassMon);
            this.Name = "FormRekapTransaksiUser";
            this.Text = "FormRekapGassMon";
            this.Load += new System.EventHandler(this.FormRekapTransaksiUser_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRekapGassMon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvRekapGassMon;
    }
}