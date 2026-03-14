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
using static Medical_Store_.BL.Bl_productDetail;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Medical_Store_
{
    public partial class frm_Product : UserControl
    {
        public frm_Product()
        {
            InitializeComponent();
            btn_Submit.Text = "Submit";
            ddlBLproduct();
        }
      
        public void ddlBLproduct()
        {
            DataTable dt= Bl_Product.selectData();
            ddlmedicine.DataSource = dt;
            ddlmedicine.DisplayMember = "product_name";
            ddlmedicine.ValueMember="product_Id";
        }
        private void btn_Submit_Click(object sender, EventArgs e) 
        {
            bl_ProductDet prod = new bl_ProductDet();
           
            if (txt_Power.Text == "")
            {
                MessageBox.Show("Enter the Medicine Power");
            }
            else if (ddl_pack.Text == "Choose PackType ")
            {
                MessageBox.Show("Choose the Medicine Pack Type");
            }
            else if (txt_type.Text == "")
            {
                MessageBox.Show("Enter the MedicineType");
            }
            else
            {




                if (btn_Submit.Text == "Submit")
                {
                    prod.product_Id = Convert.ToInt32(ddlmedicine.SelectedValue);
                    prod.med_Type = txt_type.Text;
                    prod.power = txt_Power.Text;
                    prod.packing = ddl_pack.Text;
                    Bl_productDetail.insertData(prod);
                    MessageBox.Show("Date Entered successfully");

                }
                else
                {
                    prod.product_Id = Convert.ToInt32(ddlmedicine.SelectedValue);
                    prod.med_Type = txt_type.Text;
                    prod.power = txt_Power.Text;
                    prod.packing = ddl_pack.Text;
                    prod.ID = Convert.ToInt32(lblID.Text);
                    Bl_productDetail.updateData(prod);
                    MessageBox.Show("updated successfully");
                    btn_Submit.Text = "Submit";
                    lbl_User.Text = "Product Entry";

                }
                frmDashboard obj = (frmDashboard)this.FindForm();
                obj.frmProductDetail();

            }

        }


        public void productassign(int ID)
        {
           DataTable dt= Bl_productDetail.selectspecific(ID);
            lblID.Text=Convert.ToString(ID);
            ddlmedicine.Text = dt.Rows[0]["product_name"].ToString();
            txt_Power.Text = dt.Rows[0]["Power1"].ToString();
            ddl_pack.Text = dt.Rows[0]["packing"].ToString();
            txt_type.Text = dt.Rows[0]["type"].ToString();
            btn_Submit.Text = "Update";
            lbl_User.Text = "UpdateData";
        }

        
    }
}
