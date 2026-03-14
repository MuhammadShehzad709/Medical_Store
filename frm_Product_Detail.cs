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
    public partial class frm_Product_Detail : UserControl
    {
        public frm_Product_Detail()
        {
            InitializeComponent();
            dataGridView1.DataSource = Bl_productDetail.selectData();
            DataTable dt = Bl_productDetail.selectData();
        }
        private void btnNewEntry_Click(object sender, EventArgs e)
        {
            frmDashboard obj = (frmDashboard)this.FindForm();
            obj.receivedfromProduct();
        }

        

        private void txtsearch1_TextChanged(object sender, EventArgs e)
        {
           dataGridView1.DataSource= Bl_productDetail.searchData(txtsearch1.Text);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == -1)
            //{

            //}
            if (e.ColumnIndex == 0)
            {
                int id =Convert.ToInt32 (dataGridView1.Rows[e.RowIndex].Cells["productDetail_Id"].Value.ToString());
                frmDashboard obj = (frmDashboard)this.FindForm();
                obj.productEditing(id);
            }
            if (e.ColumnIndex == 1)
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["productDetail_Id"].Value.ToString());
                MessageBox.Show("Are You Sure", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                Bl_productDetail.deleteData(id);
                dataGridView1.DataSource = Bl_productDetail.selectData();
            }

        }
    }
}
