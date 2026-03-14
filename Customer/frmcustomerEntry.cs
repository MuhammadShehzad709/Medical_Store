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
    public partial class frmcustomerEntry : UserControl
    {
        public frmcustomerEntry()
        {
            InitializeComponent();
            btnsubmit.Text = "submit";
        }
        blcustomer cust=new blcustomer();
        private void btnsubmit_Click(object sender, EventArgs e)
        {
            if(btnsubmit.Text=="submit")
            {
                cust.CustomerName=txt_customerName.Text;
                cust.CNIC=txt_CNIC.Text;
                cust.contact=txt_Contact.Text;
                cust.adress=txt_Adress.Text;
                BL_customer.insertData(cust);
                MessageBox.Show("Inserted successfullly");
            }
            else
            {
                cust.CustomerName = txt_customerName.Text;
                cust.CNIC = txt_CNIC.Text;
                cust.contact = txt_Contact.Text;
                cust.adress = txt_Adress.Text;
                cust.ID = Convert.ToInt32(lbl_costomerID.Text);
                BL_customer.updateData(cust);
                MessageBox.Show("Inserted successfullly");
                lblpresentation.Text = "Insert Data";
                btnsubmit.Text = "submit";
            }
            frmDashboard obj = (frmDashboard)this.FindForm();
            obj.customer();
        }
        public void receivdFromDashboard(int id)
        {
            DataTable dt=BL_customer.selectspecific(id);
            lbl_costomerID.Text = dt.Rows[0]["customerId"].ToString();
            txt_customerName.Text= dt.Rows[0]["customer_name"].ToString();
            txt_CNIC.Text= dt.Rows[0]["CNIC"].ToString(); 
            txt_Contact.Text= dt.Rows[0]["contact"].ToString();
            txt_Adress.Text= dt.Rows[0]["address"].ToString();
            lblpresentation.Text = "Update Data";
            btnsubmit.Text = "update";
        }
    }
}
