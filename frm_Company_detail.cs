using Medical_Store_.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Medical_Store_
{
    public partial class frm_Company_detail : UserControl
    {
        public frm_Company_detail()
        {
            InitializeComponent();
        }
        public int compId;
        public string compName;
        public string compStatus;
        public string dis_Id;
        DateTime createdNow = DateTime.Now;
        string message;
        int useId = Convert.ToInt32(UserCredential.UserID);
        string UserNam = UserCredential.UserName;


        private void frm_Company_detail_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = BL_Company.selectcompany();
        }

        private void btnentry_Click(object sender, EventArgs e)
        {
            frmDashboard dash = (frmDashboard)this.FindForm();
            dash.receivedfromcompany();

        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = BL_Company.searchcompany(txt_search.Text);
        }

      

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == 0)
            {
                compId =Convert.ToInt32 (dataGridView1.Rows[e.RowIndex].Cells["comp_Id"].Value.ToString());
                //compName = dataGridView1.Rows[e.RowIndex].Cells["comp_Name"].Value.ToString();
                //compStatus = dataGridView1.Rows[e.RowIndex].Cells["status"].Value.ToString();
                ////  dis_Id = dataGridView1.Rows[e.RowIndex].Cells["distributer_Id"].Value.ToString();

                frmDashboard dash = (frmDashboard)this.FindForm();
                dash.companyEditing(compId);
            }
            if (e.ColumnIndex == 1)
            {
                compId =Convert.ToInt32 (dataGridView1.Rows[e.RowIndex].Cells["comp_Id"].Value.ToString());
                BL_Company.deletecomp(compId);
                message = "Company '" + dataGridView1.Rows[e.RowIndex].Cells["comp_Name"].Value.ToString() + "' is deleted by";
                BL_LOG.insertData(useId, message, UserNam, createdNow);
                MessageBox.Show("Deleted successfully");
                dataGridView1.DataSource = BL_Company.selectcompany();
            }
        }
    }
}
