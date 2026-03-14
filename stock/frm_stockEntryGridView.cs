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
using static Medical_Store_.BL.BL_Wallet;

namespace Medical_Store_.stock
{
    public partial class frm_stockEntryGridView : UserControl
    {
        public frm_stockEntryGridView()
        {
            InitializeComponent();
            ddlmedicineDistributer();
        }
        float totalAmountofAllproducts;

        public void ddlmedicineDistributer()
        {
           DataTable dt= Bl_productDetail.selectforstock();
            ddlMedicineDetail.DataSource = dt;
            ddlMedicineDetail.SelectedIndex = -1;
            ddlMedicineDetail.DisplayMember = "product";
            ddlMedicineDetail.ValueMember = "productDetail_Id";
            ddlMedicineDetail.SelectedIndex = -1;
            DataTable dis=BL_Distributer.dis_Getdata();
            ddlDistributer.DataSource = dis;
            ddlDistributer.DisplayMember = "distributer_Name";
            ddlDistributer.ValueMember = "distributer_Id";
            ddlDistributer.SelectedIndex = -1;
        }

        //private void ddlMedicineDetail_TextChanged(object sender, EventArgs e)
        //{
        //    if (ddlMedicineDetail.Text == "System.Data.DataRowView")
        //    {

        //    }
        //    else if (ddlMedicineDetail.SelectedIndex == -1)
        //    {

        //    }
        //    else
        //    {
        //        DataTable dt = Bl_productDetail.selectforstockgridview(Convert.ToInt32(ddlMedicineDetail.SelectedValue.ToString()));
        //        assignValuesToGridView(dt);
        //    }
        //private void ddlDistributer_TextChanged(object sender, EventArgs e)
        //{
        //    if (ddlDistributer.Text == "System.Data.DataRowView")
        //    {

        //    }
        //    else if (ddlDistributer.SelectedIndex == -1)
        //    {

        //    }
        //    else
        //    {

        //        DataTable dt = BL_Wallet.selectPendingAmountfordistributer(Convert.ToInt32(ddlDistributer.SelectedValue.ToString()));
        //        lblpreviouspending.Text = dt.Rows[0]["pendingAmount"].ToString();
        //    }
        //    }
        
        public void assignValuesToGridView(DataTable dt)
        {
            int productDetailID =Convert.ToInt32( dt.Rows[0]["productDetail_Id"].ToString());
            int Med_ID= Convert.ToInt32(dt.Rows[0]["product_Id"].ToString());
            string Medicine = dt.Rows[0]["product_name"].ToString();
            string Power = dt.Rows[0]["Power1"].ToString();
            string Packtype = dt.Rows[0]["packing"].ToString();
            string Medtype = dt.Rows[0]["type"].ToString();
            string BatchNo = " ";
            float retailPrice = 0;
            float TotalPrice = 0;
            int stock = 0;
            string  ExtraPercentage = "";
            float totalAmount = 0;
            DateTime ExpiryDate = DateTime.Now;
            DataGridView1.Rows.Add(productDetailID,Med_ID,Medicine,Power,Packtype, Medtype, BatchNo,retailPrice,TotalPrice, stock, ExtraPercentage,totalAmount ,ExpiryDate);

        }

        private void DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex ==10 && e.RowIndex>=0)
            {
                DataGridViewRow row = DataGridView1.Rows[e.RowIndex];
                float totalprice = float.Parse(row.Cells[8].Value.ToString());
                int stock = Convert.ToInt32(row.Cells[9].Value.ToString());
                float discount = float.Parse(row.Cells[10].Value.ToString());
                float percent = discount / 100;
                float extrapercentage=(totalprice*stock)*percent;
                float TotalAmountofsingleproduct =(totalprice*stock)-extrapercentage;
                totalAmountofAllproducts += TotalAmountofsingleproduct;
                txt_currentorderAmount.Text = totalAmountofAllproducts.ToString();
                row.Cells[11].Value=TotalAmountofsingleproduct.ToString();

            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            classwallet obj = new classwallet();
            if (ddlDistributer.Text == "")
            {
                MessageBox.Show("Please Select The Distriuter");
            }
            
            else
            {
                obj.distributerId = Convert.ToInt32(ddlDistributer.SelectedValue.ToString());


                obj.custumerID = 0;
                obj.orderId = 0;
                obj.totalAmount = float.Parse(txt_currentorderAmount.Text);
                obj.paidAmount = float.Parse(txt_paidamount.Text);
                obj.remainingAmount = obj.totalAmount - obj.paidAmount;
                obj.createdAt = DateTime.Now;
                BL_Wallet.insertData(obj);
                for (int i = 0; i < DataGridView1.Rows.Count - 1; i++)
                {
                    Stock1 St = new Stock1();
                    St.productDetailId = Convert.ToInt32(DataGridView1.Rows[i].Cells["ProductDetail_Id"].Value.ToString());
                    St.productId = Convert.ToInt32(DataGridView1.Rows[i].Cells["Med_ID"].Value.ToString());
                    St.Retailprice = float.Parse(DataGridView1.Rows[i].Cells["RetailPrice"].Value.ToString());
                    St.Tp_price = float.Parse(DataGridView1.Rows[i].Cells["Total_Price"].Value.ToString());
                    St.stock = Convert.ToInt32(DataGridView1.Rows[i].Cells["Stock"].Value.ToString());
                    St.batchNo = DataGridView1.Rows[i].Cells["Batch_No"].Value.ToString();
                    St.extraPercentage = float.Parse(DataGridView1.Rows[i].Cells["ExtraPercentage"].Value.ToString());
                    St.expiryDate = Convert.ToDateTime(DataGridView1.Rows[i].Cells["ExpiryDate"].Value.ToString());
                    St.remaining = Convert.ToInt32(DataGridView1.Rows[i].Cells["Stock"].Value.ToString());
                    St.createdAt = DateTime.Now;
                    Bl_stock.insertData(St);
                }
                MessageBox.Show("submitted successfullly");
                clear();
            }
            
             
        }
        public void clear()
        {
            DataGridView1.DataSource = null;
            DataGridView1.DataSource = new DataTable();
            
            ddlDistributer.SelectedIndex = -1;
            
            ddlMedicineDetail.SelectedIndex = -1;
            lblpreviouspending.Text = "";
            txt_currentorderAmount.Clear();
           
            txt_paidamount.Clear();
            txt_Totalpending.Clear();
        }

        private void btnsubmitwalet_Click(object sender, EventArgs e)
        {
            //classwallet obj=new classwallet();
            //obj.distributerId =Convert.ToInt32(ddlDistributer.SelectedValue.ToString());
            //obj.custumerID =0;
            //obj.orderId = 0;
            //obj.totalAmount = float.Parse(txt_currentorderAmount.Text);
            //obj.paidAmount = float.Parse(txt_paidamount.Text);
            //obj.remainingAmount =obj.totalAmount-obj.paidAmount;
            //obj.createdAt = DateTime.Now;
            //BL_Wallet.insertData(obj);
            //MessageBox.Show("submitted successfully");
        }

        private void txt_paidamount_TextChanged(object sender, EventArgs e)
        {

            if (txt_paidamount.Text == "")
            {

            }
            else
            {
                float previouspending;
                float totalamount = float.Parse(txt_currentorderAmount.Text);
                float paidamount = float.Parse(txt_paidamount.Text);
                if (paidamount > totalamount)
                {
                    MessageBox.Show("You cant Enter more Amount than the current Order Amount ");
                }
                else
                {
                    if (lblpreviouspending.Text == "")
                    {
                        previouspending = 0;
                    }
               
                    else
                    {
                        previouspending = float.Parse(lblpreviouspending.Text);
                    }

                    float pendingAmount = (previouspending + totalamount) - paidamount;
                    txt_Totalpending.Text = pendingAmount.ToString();
                }
            }
        }

        //private void panel1_Paint(object sender, PaintEventArgs e)
        //{

        //}

        //private void ddlMedicineDetail_SelectedIndexChanged(object sender, EventArgs e)
        //{
          
        //}

        //private void ddlDistributer_SelectedIndexChanged(object sender, EventArgs e)
        //{
          
        //}

        //private void ddlDistributer_TextChanged(object sender, EventArgs e)
        //{
        
        //}

        //private void ddlMedicineDetail_TextChanged(object sender, EventArgs e)
        //{
          
        //}

         
        private void ddlMedicineDetail_TextChanged_1(object sender, EventArgs e)
        {
            if (ddlMedicineDetail.Text == "System.Data.DataRowView")
            {

            }

            else if (ddlMedicineDetail.SelectedIndex == -1)
            {

            }

            else
            {
                DataTable dt = Bl_productDetail.selectforstockgridview(Convert.ToInt32(ddlMedicineDetail.SelectedValue.ToString()));
                assignValuesToGridView(dt);
            }
        }

        private void ddlDistributer_TextChanged_1(object sender, EventArgs e)
        {
            if (ddlDistributer.Text == "System.Data.DataRowView")
            {

            }
            else if (ddlDistributer.SelectedIndex == -1)
            {

            }

            else
            {

                DataTable dt = BL_Wallet.selectPendingAmountfordistributer(Convert.ToInt32(ddlDistributer.SelectedValue.ToString()));
                lblpreviouspending.Text = dt.Rows[0]["pendingAmount"].ToString();
            }

        }
    }
}
