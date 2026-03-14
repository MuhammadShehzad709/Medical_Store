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

namespace Medical_Store_.ReturnMedicine
{
    public partial class frm_ReturnMedicine : UserControl
    {
        public frm_ReturnMedicine()
        {
            InitializeComponent();
            DataGridView1.DataSource = Bl_ReturnMedicine.GetData();
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {

        }

         

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            frmDashboard obj=(frmDashboard)this.FindForm();
            int id = 0;
            obj.receivedFromReturnMedicineDetail(id);
        }
    }
}
