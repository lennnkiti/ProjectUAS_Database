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
        public FormAdmin(User user)
        {
            InitializeComponent();
            userLogin = user;
        }
        public User userLogin;
        private void FormAdmin_Load(object sender, EventArgs e)
        {
            comboBoxAlasanCancel.Visible = false;
            radioButtonRekapMotor.Checked = true;
            
            // Format DateTimePicker
            dateTimePickerWaktuMinimal.Format = DateTimePickerFormat.Custom;
            dateTimePickerWaktuMinimal.CustomFormat = "dd MMM yyyy";
            dateTimePickerWaktuMaksimal.Format = DateTimePickerFormat.Custom;
            dateTimePickerWaktuMaksimal.CustomFormat = "dd MMM yyyy";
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

               

                if (radioButtonRekapMotor.Checked)
                {
                    List<RekapUsiaKendaraan> usiaKendaraan = RekapUsiaKendaraan.AmbilRekapUsia();
                    dataGridViewData.DataSource = null;
                    dataGridViewData.DataSource = usiaKendaraan;

                }
                else if (radioButtonSemuaTransaksi.Checked)
                {
                    List<NotaGasLiveryView> semuaTransaksi = NotaGasLiveryView.BacaTransaksiSemua(start, end);
                    dataGridViewData.DataSource = null;
                    dataGridViewData.DataSource = semuaTransaksi;
                }
                else if (radioButtonDriverReport.Checked)
                {
                    List<ReportOrder> report = ReportOrder.BacaReportOrder(start, end);
                    dataGridViewData.DataSource = null;
                    dataGridViewData.DataSource = report;
                    dataGridViewData.Columns["RequestOrder"].Visible = false;
                }
                else if (radioButtonDriverCancel.Checked)
                {
                    List<RekapCancelDriver> cancelOrder = RekapCancelDriver.AmbilRekapCancel(start, end);

                    dataGridViewData.DataSource = null;
                    dataGridViewData.DataSource = cancelOrder;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error displaying report: " + ex.Message);
            }
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridViewData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
