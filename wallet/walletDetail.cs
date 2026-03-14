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

namespace Medical_Store_.wallet
{
    public partial class walletDetail : UserControl
    {
        public walletDetail()
        {
            InitializeComponent();
            select();

        }
        public void select()
        {
            DataTable dt = BL_Wallet.selectData();
            DataGridView1.DataSource = dt;
        }

        private void btnNewentry_Click(object sender, EventArgs e)
        {
            int waletid = 0;
            int orderid = 0;
            frmDashboard obj = (frmDashboard)this.FindForm();
            obj.receivedFromwaletDetail(waletid,orderid);
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex==0)
            {
                int waletID = Convert.ToInt32(DataGridView1.Rows[e.RowIndex].Cells["waletID"].Value.ToString());
                int  OrderID = Convert.ToInt32(DataGridView1.Rows[e.RowIndex].Cells["OrderID"].Value.ToString());
                string status = DataGridView1.Rows[e.RowIndex].Cells["orderStatus"].Value.ToString();
                if(status== "pending")
                {
                    frmDashboard obj = (frmDashboard)this.FindForm();
                    obj.receivedFromwaletDetail(waletID, OrderID);
                }
                else
                {
                    MessageBox.Show("NO Pending is Here");
                }
                 
              
            }
            if(e.ColumnIndex==1)
            {
                int waletId =Convert.ToInt32( DataGridView1.Rows[e.RowIndex].Cells["waletID"].Value.ToString());
                string distributer= DataGridView1.Rows[e.RowIndex].Cells["Distributer_Name"].Value.ToString();
                string customer= DataGridView1.Rows[e.RowIndex].Cells["customer_name"].Value.ToString();
                DataTable dt = BL_Wallet.specificselectformessageBox(waletId);
                int customerID =Convert.ToInt32 (dt.Rows[0]["CustomerId"].ToString());
                int distributerID= Convert.ToInt32(dt.Rows[0]["DistributerId"].ToString());
                string RemainingAmount;
                if (customerID==0)
                {
                   DataTable dis= BL_Wallet.selectPendingAmountfordistributer(distributerID);
                     RemainingAmount = dis.Rows[0]["pendingAmount"].ToString();
                    MessageBox.Show("The Amount That Store have To Pay to Distributer '"+ distributer + "' Is: " + RemainingAmount);
                        
                        
                }
                else
                {
                   DataTable cus= BL_Wallet.selectPendingAmountforcustomer(customerID);
                    RemainingAmount= cus.Rows[0]["pendingAmount"].ToString();
                    MessageBox.Show("The Amount that the Customer '"+ customer + "' Have To pay is: " + RemainingAmount);
                }
            }
        }
    }
}
