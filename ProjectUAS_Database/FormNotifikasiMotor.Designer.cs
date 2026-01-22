namespace ProjectUAS_Database
{
    partial class FormNotifikasiMotor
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
            this.label3 = new System.Windows.Forms.Label();
            this.buttonBatal = new System.Windows.Forms.Button();
            this.dgvDataMotor = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDataMotor)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Khaki;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(13, 9);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(600, 73);
            this.label3.TabIndex = 82;
            this.label3.Text = "DRIVER";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonBatal
            // 
            this.buttonBatal.BackColor = System.Drawing.Color.Khaki;
            this.buttonBatal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonBatal.Location = new System.Drawing.Point(13, 479);
            this.buttonBatal.Margin = new System.Windows.Forms.Padding(4);
            this.buttonBatal.Name = "buttonBatal";
            this.buttonBatal.Size = new System.Drawing.Size(133, 43);
            this.buttonBatal.TabIndex = 81;
            this.buttonBatal.Text = "Back";
            this.buttonBatal.UseVisualStyleBackColor = false;
            this.buttonBatal.Click += new System.EventHandler(this.buttonBatal_Click);
            // 
            // dgvDataMotor
            // 
            this.dgvDataMotor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDataMotor.Location = new System.Drawing.Point(13, 103);
            this.dgvDataMotor.Name = "dgvDataMotor";
            this.dgvDataMotor.RowHeadersWidth = 51;
            this.dgvDataMotor.RowTemplate.Height = 24;
            this.dgvDataMotor.Size = new System.Drawing.Size(600, 360);
            this.dgvDataMotor.TabIndex = 80;
            this.dgvDataMotor.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDataMotor_CellContentClick);
            // 
            // FormNotifikasiMotor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(691, 558);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonBatal);
            this.Controls.Add(this.dgvDataMotor);
            this.Name = "FormNotifikasiMotor";
            this.Text = "FormNotifikasiMotor";
            this.Load += new System.EventHandler(this.FormNotifikasiMotor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDataMotor)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonBatal;
        private System.Windows.Forms.DataGridView dgvDataMotor;
    }
}