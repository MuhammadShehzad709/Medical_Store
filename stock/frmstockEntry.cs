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
    public partial class frmstockEntry : UserControl
    {
        public frmstockEntry()
        {
            InitializeComponent();
            Btnsubmit.Text = "submit";
            blproductandproductdetail();
        }
        int id=0;
        int ID;
      
        public void blproductandproductdetail()
        {
            //DataTable dt = Bl_Product.selectData();
            DataTable ds= Bl_productDetail.selectData();
            ddl_productdetail.DataSource = ds;
            ddl_productdetail.DisplayMember = "product_name";
            ddl_productdetail.ValueMember = "productDetail_Id";
        }
        private void ddl_productdetail_TextChanged(object sender, EventArgs e)
        {
           

            if (id== 0)
            {
                id = 1;
            }
            else
            {
                id = Convert.ToInt32(ddl_productdetail.SelectedValue);

                DataTable dt= Bl_productDetail.selectforstockgridview(id);
                txt_medicineName.Text = dt.Rows[0]["product_name"].ToString();
                ID = Convert.ToInt32(dt.Rows[0]["product_Id"].ToString());

            }
        }

        private void Btnsubmit_Click(object sender, EventArgs e)
        {
            Stock1 stok=new Stock1();
            if (Btnsubmit.Text == "submit")
            {
                stok.productDetailId = Convert.ToInt32(ddl_productdetail.SelectedValue);
                stok.productId = ID;
                stok.Retailprice = float.Parse(txt_reatailPrice.Text);
                stok.Tp_price = float.Parse(txt_TpPrice.Text);
                stok.stock = Convert.ToInt32(txt_Stock.Text);
                stok.batchNo = txt_Batch_No.Text;
                stok.extraPercentage = float.Parse(txt_extrapercentage.Text);
               // stok.packtype = Convert.ToInt32(ddl_packtype.Text);
                stok.expiryDate = dateTimePicker1.Value;
                stok.createdAt = DateTime.Now;
                Bl_stock.insertData(stok);
                MessageBox.Show("Inserted succcessfully");
            }
            else
            {
                stok.stockId =Convert.ToInt32( lblstock.Text);
                stok.productDetailId = Convert.ToInt32(ddl_productdetail.SelectedValue);
                stok.productId = ID;
                stok.Retailprice = float.Parse(txt_reatailPrice.Text);
                stok.Tp_price = float.Parse(txt_TpPrice.Text);
                stok.stock = Convert.ToInt32(txt_Stock.Text);
                stok.batchNo = txt_Batch_No.Text;
                stok.extraPercentage = float.Parse(txt_extrapercentage.Text);
              //  stok.packtype = Convert.ToInt32(ddl_packtype.Text);
                stok.expiryDate = dateTimePicker1.Value;
                stok.createdAt = DateTime.Now;
                Bl_stock.updateData(stok);
                MessageBox.Show("Updated succcessfully");
                Btnsubmit.Text = "submit";
                lblpresentation.Text = "UpdateData";
            }
            frmDashboard obj = (frmDashboard)this.FindForm();
            obj.stock();

        }
        public void receivedfromdashboard(int id)
        {
            DataTable dt = Bl_stock.specificselect(id);
            lblstock.Text =dt.Rows[0]["StockId"].ToString();
            ddl_productdetail.Text= dt.Rows[0]["product_name"].ToString();
            txt_medicineName.Text = dt.Rows[0]["product_name"].ToString();
            txt_reatailPrice.Text= dt.Rows[0]["RetailPrice"].ToString();
            txt_TpPrice.Text= dt.Rows[0]["TpPrice"].ToString();
            txt_Stock.Text= dt.Rows[0]["Stock"].ToString();
            txt_Batch_No.Text= dt.Rows[0]["BatchNo"].ToString();
            txt_extrapercentage.Text= dt.Rows[0]["ExtraPercentage"].ToString();
            ddl_packtype.Text= dt.Rows[0]["PackType"].ToString();
            dateTimePicker1.Value = Convert.ToDateTime(dt.Rows[0]["ExpiryDate"].ToString());
            Btnsubmit.Text = "Update";
            lblpresentation.Text = "UpdateData";

        }

        
    }
}
