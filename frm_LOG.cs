using Medical_Store_.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Medical_Store_
{
    public partial class frm_LOG : UserControl
    {
        public frm_LOG()
        {
            InitializeComponent();
        }

        
        private void frm_LOG_Load(object sender, EventArgs e)
        {
            DataGridView1.DataSource = BL_LOG.Getdata();
        }
    }
}
