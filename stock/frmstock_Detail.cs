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

namespace Medical_Store_.stock
{
    public partial class frmstock_Detail : UserControl
    {
        public frmstock_Detail()
        {
            InitializeComponent();
        }
        int id = 0;
        string ID;
        private void btnNewentry_Click(object sender, EventArgs e)
        {
            frmDashboard obj = (frmDashboard)this.FindForm();
            obj.recievedfromstockdetail(id);
        }

        private void frmstock_Detail_Load(object sender, EventArgs e)
        {
            DataTable dt = Bl_stock.selectData();
            DataGridView1.DataSource = dt;
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                //id = Convert.ToInt32(DataGridView1.Rows[e.RowIndex].Cells["StockId"].Value.ToString());
                //frmDashboard obj = (frmDashboard)this.FindForm();
                //obj.recievedfromstockdetail(id);
            }

        }
    }
}
