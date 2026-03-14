using Medical_Store_.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Medical_Store_.BL.BL_Wallet;

namespace Medical_Store_.wallet
{
    public partial class walletEntry : UserControl
    {
        public walletEntry()
        {
            InitializeComponent();
            btnsubmit.Text = "submit";
            ddlcompdis();
         
        }
        int ORDERID;
        float returnAmount;

        public void ddlcompdis()
        {
            DataTable dt = BL_customer.selectData();
            ddl_customer.DataSource = dt;
            ddl_customer.DisplayMember = "customer_name";
            ddl_customer.ValueMember = "customerId";
            ddl_customer.SelectedIndex =-1;
            DataTable ds = BL_Distributer.dis_Getdata();
            ddl_distributer.DataSource = ds;
            ddl_distributer.DisplayMember = "distributer_Name";
            ddl_distributer.ValueMember = "distributer_Id";
            ddl_distributer.SelectedIndex = -1;
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            classwallet obj = new classwallet();
           
            if (btnsubmit.Text == "submit")
            {
                     if (ddl_customer.SelectedIndex == -1)
                    {
                        obj.custumerID = 0;
                        obj.distributerId = Convert.ToInt32(ddl_distributer.SelectedValue);
                    }
                    else
                    {
                        obj.custumerID = Convert.ToInt32(ddl_customer.SelectedValue);
                        obj.distributerId = 0;
                    }
                obj.orderId = 0;
                float totalAmount = float.Parse(txt_TotalAmount.Text);
                obj.paidAmount = float.Parse(txt_PaidAmount.Text);
                obj.remainingAmount = float.Parse(txt_RemainngAmount.Text);
                obj.createdAt = DateTime.Now;
                obj.returnAmount = 0;
                if (obj.paidAmount <= totalAmount)
                {
                    BL_Wallet.insertData(obj);
                    MessageBox.Show("submitted successfully");
                    frmDashboard dash = (frmDashboard)this.FindForm();
                    dash.walet();

                }
            }
            else
            {
                obj.waletId = Convert.ToInt32(lbl_waletID.Text);
                obj.custumerID = Convert.ToInt32(ddl_customer.SelectedValue);
                obj.distributerId = Convert.ToInt32(ddl_distributer.SelectedValue);
                obj.orderId = ORDERID;               
                obj.paidAmount = float.Parse(txt_PaidAmount.Text);
                obj.totalAmount = float.Parse(txt_TotalAmount.Text);
                obj.remainingAmount = float.Parse(txt_RemainngAmount.Text);
                obj.returnAmount = returnAmount;
                obj.createdAt = DateTime.Now;
                if (obj.paidAmount <= obj.totalAmount)
                {
                    BL_Wallet.updateData(obj);
                    Bl_Order.updateOrderstatus(ddl_OrdeStatus.Text, ORDERID);
                    MessageBox.Show("Updated successfully");
                    btnsubmit.Text = "submit";
                    lblpresentation.Text = "walletEntry";
                    frmDashboard dash = new frmDashboard();
                    dash.walet();
                }
            }

        }

        private void ddl_customer_TextChanged(object sender, EventArgs e)
        {
            if (ddl_customer.Text == "System.Data.DataRowView")
            {

            }
            else if (ddl_customer.SelectedIndex == -1)
            {
            }
            else
            {
                int customerID = Convert.ToInt32(ddl_customer.SelectedValue.ToString());
                DataTable dt = BL_Wallet.selectPendingAmountforcustomer(customerID);
                txt_TotalAmount.Text = dt.Rows[0]["pendingAmount"].ToString();
                ddl_distributer.SelectedIndex = -1;


            }
        }

        private void txt_PaidAmount_TextChanged(object sender, EventArgs e)
        {
            if(txt_PaidAmount.Text=="")
            {

            }
            else
            {
                float totalAmount=float.Parse (txt_TotalAmount.Text);
                float paidAmount = float.Parse(txt_PaidAmount.Text);
                float remainingAmount=0;
                if (paidAmount > totalAmount)
                {
                    MessageBox.Show("Your pending is less then Your PaidAmount");

                }
                else
                {
                     remainingAmount = totalAmount - paidAmount;
                  
                }
                txt_RemainngAmount.Text = remainingAmount.ToString();
            }
        }

        private void ddl_distributer_TextChanged(object sender, EventArgs e)
        {
            if (ddl_distributer.Text == "System.Data.DataRowView")
            {

            }
            else if (ddl_distributer.SelectedIndex == -1)
            {
            }
            else
            {
                int distributer = Convert.ToInt32(ddl_distributer.SelectedValue.ToString());
                DataTable dt = BL_Wallet.selectPendingAmountfordistributer(distributer);
                txt_TotalAmount.Text = dt.Rows[0]["pendingAmount"].ToString();
                ddl_customer.SelectedIndex = -1;
            }
        }
        public void recievedfromdashboard(int waletID,int OrderID)
        {
            DataTable dt = BL_Wallet.specificselect(waletID);
            lbl_waletID.Text = dt.Rows[0]["waletID"].ToString();
            ddl_customer.Text = dt.Rows[0]["customer_name"].ToString();
            txt_TotalAmount.Text = dt.Rows[0]["TotalAmount"].ToString();
            txt_PaidAmount.Text = dt.Rows[0]["PaidAmount"].ToString();
            txt_RemainngAmount.Text = dt.Rows[0]["RemainingAmount"].ToString();
            ddl_OrdeStatus.Text = dt.Rows[0]["orderStatus"].ToString();
            returnAmount =float.Parse(dt.Rows[0]["returnAmount"].ToString());
            ORDERID = OrderID;
            btnsubmit.Text = "update";
            lblpresentation.Text = "Update Data";
            

        }
    }
}
