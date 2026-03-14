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

namespace Medical_Store_.Customer
{
    public partial class frmcustomerDetail : UserControl
    {
        public frmcustomerDetail()
        {
            InitializeComponent();
            select();

        }
        public void select()
        {
            DataTable dt = BL_customer.selectData();
            DataGridView1.DataSource = dt;
        }
        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            DataTable dt= BL_customer.search(txt_search.Text);
            DataGridView1.DataSource = dt;
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex == 0)
            {
                int id = Convert.ToInt32(DataGridView1.Rows[e.RowIndex].Cells["customerId"].Value.ToString());
                frmDashboard obj = (frmDashboard)this.FindForm();
                obj.receivedfromcustomerDetail(id);

            }
            if(e.ColumnIndex== 1)
            {
                int id = Convert.ToInt32(DataGridView1.Rows[e.RowIndex].Cells["customerId"].Value.ToString());
                BL_customer.Delete(id);
                DataTable dt = BL_customer.selectData();
                select();
            }
        }

        private void btnNewEntry_Click(object sender, EventArgs e)
        {
            int id = 0;
            frmDashboard obj = (frmDashboard)this.FindForm();
            obj.receivedfromcustomerDetail(id);
        }
    }
}
