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
    public partial class FormHistoryDriver : Form
    {
        public FormHistoryDriver(User user)
        {
            InitializeComponent();
            userLogin = user;
        }
        public User userLogin;
        private void FormHistoryDriver_Load(object sender, EventArgs e)
        {

        }
    }
}
