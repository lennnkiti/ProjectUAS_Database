using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassPOS;

namespace ProjectUAS_Database
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            comboBoxAlasanCancel.Visible = false;
            radioButtonRekapMotor.Checked = true;
            
            // Format DateTimePicker
            dateTimePickerWaktuMinimal.Format = DateTimePickerFormat.Custom;
            dateTimePickerWaktuMinimal.CustomFormat = "dd MMM yyyy";
            dateTimePickerWaktuMaksimal.Format = DateTimePickerFormat.Custom;
            dateTimePickerWaktuMaksimal.CustomFormat = "dd MMM yyyy";

            // Load Combobox content
            List<string> reasons = RequestOrder.AmbilAlasanCancel();
            comboBoxAlasanCancel.DataSource = reasons;
        }

        private void radioButtonDriverCancel_CheckedChanged(object sender, EventArgs e)
        {
            comboBoxAlasanCancel.Visible = radioButtonDriverCancel.Checked;
        }

        private void buttonCari_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime start = dateTimePickerWaktuMinimal.Value.Date; // 00:00:00
                DateTime end = dateTimePickerWaktuMaksimal.Value.Date.AddDays(1).AddTicks(-1); // 23:59:59

                if (start > end)
                {
                    MessageBox.Show("Tanggal awal tidak boleh lebih besar dari tanggal akhir.");
                    return;
                }

                List<AdminReport> data = new List<AdminReport>();

                if (radioButtonRekapMotor.Checked)
                {
                    data = Kendaraan.BacaRekapUmur(start, end);
                }
                else if (radioButtonSemuaTransaksi.Checked)
                {
                    data = RequestOrder.BacaRekapTransaksi(start, end);
                }
                else if (radioButtonDriverReport.Checked)
                {
                    data = ReportOrder.BacaRekapDriverReport(start, end);
                }
                else if (radioButtonDriverCancel.Checked)
                {
                    string alasan = "";
                    if (comboBoxAlasanCancel.SelectedIndex >= 0) 
                        alasan = comboBoxAlasanCancel.SelectedValue.ToString();
                    
                    // Allow empty reason if user wants all cancels
                    // But requirement says "dikelompokkan berdasarkan alasan... combobox ini akan muncul"
                    // If comboBox is visible, user likely wants to filter.
                    
                    data = RequestOrder.BacaRekapCancel(start, end, alasan);
                }

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = data;

                if (dataGridView1.ColumnCount > 0)
                {
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    // Format columns
                    if (dataGridView1.Columns.Contains("Tanggal")) dataGridView1.Columns["Tanggal"].DefaultCellStyle.Format = "dd MMM yyyy HH:mm:ss";
                    if (dataGridView1.Columns.Contains("Jumlah")) dataGridView1.Columns["Jumlah"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error displaying report: " + ex.Message);
            }
        }
    }
}
