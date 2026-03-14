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
    public partial class frmProductEntry : UserControl
    {
        public frmProductEntry()
        {
            InitializeComponent();
            receivedfromblcompany();
        }
        product prod = new product();
        private void frmProductEntry_Load(object sender, EventArgs e)
        {
            
        }
        public void receivedfromblcompany()
        {
            DataTable dt= BL_Company.selectcompany();
            ddlcompany.DataSource = dt;
            ddlcompany.DisplayMember = "comp_Name";
            ddlcompany.ValueMember = "comp_Id";
        }
        private void btn_Submit_Click(object sender, EventArgs e)
        {
            if(txt_product.Text=="")
            {
                MessageBox.Show("Enter the Medicine");
            }
            else if (txt_formula.Text == "")
            {
                MessageBox.Show("Enter the Formula Of Medicine");
            }
            else
            {


                if (btn_Submit.Text == "submit")
                {
                    prod.medicine = txt_product.Text;
                    prod.Formula = txt_formula.Text;
                    prod.comp_ID = Convert.ToInt32(ddlcompany.SelectedValue);
                    Bl_Product.insertData(prod);
                    MessageBox.Show("inserted successfully");
                }
                else
                {
                    prod.ID = Convert.ToInt32(lblID.Text);
                    prod.medicine = txt_product.Text;
                    prod.Formula = txt_formula.Text;
                    prod.comp_ID = Convert.ToInt32(ddlcompany.SelectedValue);
                    Bl_Product.updateData(prod);
                    MessageBox.Show("updated successfully");
                    btn_Submit.Text = "submit";
                }
                frmDashboard obj = (frmDashboard)this.FindForm();
                obj.frm_product();
            }
        }
        public void recievedfromdashboard(int ID)
        {
            DataTable dt = Bl_Product.selectspecific(ID);
            lblID.Text = Convert.ToString(ID);
            txt_product.Text = dt.Rows[0]["product_name"].ToString();
            txt_formula.Text = dt.Rows[0]["Formula"].ToString();
            ddlcompany.Text = dt.Rows[0]["comp_Name"].ToString();
            btn_Submit.Text = "update";

        }
        
    }
}
