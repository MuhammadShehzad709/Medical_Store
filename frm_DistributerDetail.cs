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
    public partial class frm_DistributerDetail : UserControl
    {
        public frm_DistributerDetail()
        {
            InitializeComponent();
        }
        public string disId;
        public string disName;
        public string disAddress;
        public string disPhone;
        public string disStatus;


        private void frm_DistributerDetail_Load(object sender, EventArgs e)
        {


            dataGridView1.DataSource = BL_Distributer.dis_Getdata();

        }
        DateTime createdNow = DateTime.Now;
        string message;
        int useId = Convert.ToInt32(UserCredential.UserID);
        string UserNam = UserCredential.UserName;
   

      

        private void btnentry_Click_1(object sender, EventArgs e)
        {
            frmDashboard dash = (frmDashboard)this.FindForm();
            dash.receivedfromdistributer();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
     
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            BL_Distributer.searchDistributer(txt_search.Text);
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                disId = (dataGridView1.Rows[e.RowIndex].Cells["distributer_Id"].Value.ToString());
                disName = dataGridView1.Rows[e.RowIndex].Cells["distributer_Name"].Value.ToString();
                disAddress = dataGridView1.Rows[e.RowIndex].Cells["Adress"].Value.ToString();
                disPhone = dataGridView1.Rows[e.RowIndex].Cells["Phone_No"].Value.ToString();
                disStatus = dataGridView1.Rows[e.RowIndex].Cells["status"].Value.ToString();

                frmDashboard dash = (frmDashboard)this.FindForm();
                dash.distributerEditing(disId, disName, disAddress, disPhone, disStatus);


            }
            if (e.ColumnIndex == 1)
            {
                disId = dataGridView1.Rows[e.RowIndex].Cells["distributer_Id"].Value.ToString();
                message = "Distributer '" + dataGridView1.Rows[e.RowIndex].Cells["distributer_Name"].Value.ToString() + "' is deleted by";
                //   MessageBox.Show("Are You Sure", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                BL_LOG.insertData(useId, message, UserNam, createdNow);
                int ID = Convert.ToInt32(disId);
                BL_Distributer.deleteDistributer(ID);
                MessageBox.Show("Are You Sure", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                dataGridView1.DataSource = BL_Distributer.dis_Getdata();


            }
        }
    }
}
