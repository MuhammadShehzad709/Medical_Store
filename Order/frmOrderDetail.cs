using Medical_Store_.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Medical_Store_.Order
{
    public partial class frmOrderDetail : UserControl
    {
        public frmOrderDetail()
        {
            InitializeComponent();
            
        }
        public void select(string label)
        {
            if (label == "Order Item Detail") 
            { 
                lblpresentation.Text = label;
                DataTable dt = BL_OrderItem.selectData();
                DataGridView1.DataSource = dt;
            }
            else
            {
                lblpresentation.Text = "Order Detail";
                DataTable dt = Bl_Order.select();
                DataGridView1 .DataSource = dt;
            }
            
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            frmDashboard obj = (frmDashboard)this.FindForm();
            obj.order();
        }
    }
}
