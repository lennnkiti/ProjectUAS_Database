namespace ProjectUAS_Database
{
    partial class FormGassMon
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
            this.dgvGassMon = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGassMon)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvGassMon
            // 
            this.dgvGassMon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGassMon.Location = new System.Drawing.Point(30, 63);
            this.dgvGassMon.Name = "dgvGassMon";
            this.dgvGassMon.RowHeadersWidth = 51;
            this.dgvGassMon.RowTemplate.Height = 24;
            this.dgvGassMon.Size = new System.Drawing.Size(983, 431);
            this.dgvGassMon.TabIndex = 0;
            // 
            // FormGassMon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1061, 612);
            this.Controls.Add(this.dgvGassMon);
            this.Name = "FormGassMon";
            this.Text = "FormGassMon";
            this.Load += new System.EventHandler(this.FormGassMon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGassMon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvGassMon;
    }
}