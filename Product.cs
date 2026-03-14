using Medical_Store_.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Medical_Store_
{
    public partial class frmProduct : UserControl
    {
        public frmProduct()
        {
            InitializeComponent();
        }
        public int ID;
        private void frmProduct_Load(object sender, EventArgs e)
        {
            DataGridView1.DataSource = Bl_Product.selectData();
        }

        private void btnNewEntry_Click(object sender, EventArgs e)
        {
            frmDashboard obj = (frmDashboard)this.FindForm();
            obj.recievedfromproductentry();

        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                ID =Convert.ToInt32(DataGridView1.Rows[e.RowIndex].Cells["product_Id"].Value.ToString());
                frmDashboard obj=(frmDashboard)this.FindForm();
                obj.receivedfromproduct(ID);
            }
            if(e.ColumnIndex== 1)
            {
                ID = Convert.ToInt32(DataGridView1.Rows[e.RowIndex].Cells["product_Id"].Value.ToString());
                Bl_Product.deleteproduct(ID);
                MessageBox.Show("deleted successfully");
                DataGridView1.DataSource = Bl_Product.selectData();

            }
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            DataGridView1.DataSource = Bl_Product.searchproduct(txt_search.Text);
        }
    }
}
