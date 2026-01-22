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
            this.label3 = new System.Windows.Forms.Label();
            this.buttonKembali = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGassMon)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvGassMon
            // 
            this.dgvGassMon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGassMon.Location = new System.Drawing.Point(35, 118);
            this.dgvGassMon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvGassMon.Name = "dgvGassMon";
            this.dgvGassMon.RowHeadersWidth = 51;
            this.dgvGassMon.RowTemplate.Height = 24;
            this.dgvGassMon.Size = new System.Drawing.Size(983, 431);
            this.dgvGassMon.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Khaki;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(35, 26);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(983, 73);
            this.label3.TabIndex = 79;
            this.label3.Text = "REKAP GASSMON";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonKembali
            // 
            this.buttonKembali.BackColor = System.Drawing.Color.Khaki;
            this.buttonKembali.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonKembali.Location = new System.Drawing.Point(885, 569);
            this.buttonKembali.Margin = new System.Windows.Forms.Padding(4);
            this.buttonKembali.Name = "buttonKembali";
            this.buttonKembali.Size = new System.Drawing.Size(133, 43);
            this.buttonKembali.TabIndex = 80;
            this.buttonKembali.Text = "Exit";
            this.buttonKembali.UseVisualStyleBackColor = false;
            this.buttonKembali.Click += new System.EventHandler(this.buttonKembali_Click);
            // 
            // FormGassMon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1061, 635);
            this.Controls.Add(this.buttonKembali);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvGassMon);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormGassMon";
            this.Text = "FormGassMon";
            this.Load += new System.EventHandler(this.FormGassMon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGassMon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvGassMon;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonKembali;
    }
}