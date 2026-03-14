using Medical_Store_.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static Medical_Store_.BL.BL_Wallet;

namespace Medical_Store_.Order
{
    public partial class frm_orderDetailEntry : UserControl
    {
        public frm_orderDetailEntry()
        {
            InitializeComponent();
            ddlsettings();
        }
        int ID = 0;
        int id = 0;
        int OrderId;
        float TotalAmountofAllMed;


        public void ddlsettings()
        {
            DataTable dt = Bl_stock.selectforDDlOrder();
            
            ddl_productdetail.DataSource = dt;
            ddl_productdetail.DisplayMember = "ProductPower";
            ddl_productdetail.ValueMember = "StockId";
            ddl_productdetail.SelectedIndex = -1;
            DataTable ds = BL_customer.selectData();
            ddl_customer.DataSource = ds;
            ddl_customer.DisplayMember = "customer_name";
            ddl_customer.ValueMember = "customerId";
            ddl_customer.SelectedIndex = -1;

        }

         
        public void AssignValuesToGridView(DataTable dt)
        {
            if (dt != null)
            {
                int stock_ID = Convert.ToInt32(dt.Rows[0]["StockId"].ToString());
                int Med_Id = Convert.ToInt32(dt.Rows[0]["productDetail_Id"].ToString());
                string Medicine = dt.Rows[0]["product_name"].ToString();
                string Formula = dt.Rows[0]["Formula"].ToString();
                string Power = dt.Rows[0]["Power1"].ToString();
                float RetailPrice = float.Parse(dt.Rows[0]["RetailPrice"].ToString());
                float TotalPrice = float.Parse(dt.Rows[0]["TpPrice"].ToString());
                int stock = Convert.ToInt32(dt.Rows[0]["remaining"].ToString());
                int quantity = 0;

                int Discount = 0;
                int TotalAmount = 0;
                DataGridView1.Rows.Add(OrderId,stock_ID,Med_Id, Medicine, Formula, Power, RetailPrice, TotalPrice, stock, quantity, Discount, TotalAmount);
            }
        }
        private void btnsubmitOrder_Click(object sender, EventArgs e)
        {

            int customerID;
            string orderstatus;
            DateTime createdAt = DateTime.Now;
            string walkingcustomer = txt_cutomer.Text;
            if(walkingcustomer=="")
            {
                orderstatus = ddl_orderStatus.Text;
                customerID = Convert.ToInt32(ddl_customer.SelectedValue);
                DataTable dt = BL_Wallet.selectPendingAmountforcustomer(customerID);
                lblpreviouspending.Text = dt.Rows[0]["pendingAmount"].ToString();
            }
            else
            {
                orderstatus = "received";
                customerID = 0;
                lblpreviouspending.Text = "0";
            }
            OrderId = Bl_Order.insertData(customerID, walkingcustomer, orderstatus, createdAt);
            MessageBox.Show("Submitted successfully");
           

           
            if(orderstatus== "pending")
            {
                txt_paidamount.Text = "0";
                txt_paidamount.ReadOnly=true;
            }

        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //    if(e.ColumnIndex==9)
            //    {
            //        if (e.RowIndex == -1)
            //        {
            //        }
            //        else
            //        {

            //            string totalamount = DataGridView1.Rows[e.RowIndex].Cells["Quantity"].Value.ToString();

            //            MessageBox.Show("submitted successfully");
            //        }
            //    }
        }

        private void DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 10 && e.RowIndex >= 0)
            {
                
                DataGridViewRow row = DataGridView1.Rows[e.RowIndex];
                int stock = Convert.ToInt32(row.Cells[8].Value);
                int Quantity = Convert.ToInt32(row.Cells[9].Value);
                if (Quantity > stock)
                {
                    MessageBox.Show("U have a less stock ");
                }
                else
                {
                    float discount = float.Parse(row.Cells[10].Value.ToString());
                    float Retail = float.Parse(row.Cells[6].Value.ToString());
                    float discountpercent = discount / 100;
                    float percent = (Quantity * Retail) * discountpercent;
                    float TotalAmountofsinglemedice = (Quantity * Retail) - percent;
                    TotalAmountofAllMed += TotalAmountofsinglemedice;
                    txt_currentorderAmount.Text = Convert.ToString(TotalAmountofAllMed);
                    txt_Totalpending.Text = Convert.ToString(TotalAmountofAllMed);
                    row.Cells[11].Value = TotalAmountofsinglemedice;

                }

            }
        }

        private void btnsubmitwalet_Click(object sender, EventArgs e)
        {
            classwallet obj = new classwallet();
            if(ddl_customer.Text=="")
            {
                obj.custumerID = 0;
            }
            else 
            {
                obj.custumerID = Convert.ToInt32(ddl_customer.SelectedValue.ToString());
            }
           
            obj.distributerId = 0;
            obj.orderId = OrderId;
            obj.totalAmount = float.Parse(txt_currentorderAmount.Text);
            if (txt_paidamount.Text == "")
            {
                MessageBox.Show("Enter Your Paid Amount");
            }
            else
            {
                obj.paidAmount = float.Parse(txt_paidamount.Text);
            }
            obj.remainingAmount = obj.totalAmount - obj.paidAmount;
            obj.returnAmount = 0;
            obj.createdAt = DateTime.Now;
            if (txt_cutomer.Text != "")
            {
                if (obj.totalAmount == obj.paidAmount)
                {
                    BL_Wallet.insertData(obj);
                    MessageBox.Show("Submitted successfully");
                }
                else
                {
                    MessageBox.Show("soory You can't Enter More or less amount than the paidAmount ");
                }
            }
            else
            {
                BL_Wallet.insertData(obj);
                MessageBox.Show("Submitted successfully");
            }
        }

        private void txt_paidamount_TextChanged(object sender, EventArgs e)
        {
            if (txt_paidamount.Text=="")
            {
            
            }
            else
            {
                float previouspending;
                float totalamount;
                if (txt_currentorderAmount.Text == "")
                {
                    totalamount = 0;
                }
                else 
                {
                    totalamount = float.Parse(txt_currentorderAmount.Text);
                }
                float paidamount = float.Parse(txt_paidamount.Text);
                if (paidamount > totalamount)
                {
                    MessageBox.Show("You cant Enter more Amount than the current Amount ");
                }
                else
                {
                    if(lblpreviouspending.Text=="")
                    {
                         previouspending = 0;
                    }
                    else
                    {
                        previouspending=float.Parse(lblpreviouspending.Text);
                    }
                    
                    float pendingAmount =(previouspending+ totalamount) - paidamount;
                    txt_Totalpending.Text = pendingAmount.ToString();
                }
            }
        }
        public void clear()
        {
            DataGridView1.DataSource = null;
            DataGridView1.DataSource = new DataTable();
       //     DataGridView1.Rows.Clear();
            ddl_customer.SelectedIndex = -1;
            ddl_orderStatus.SelectedIndex = -1;
            ddl_productdetail.SelectedIndex = -1;
            lblpreviouspending.Text = "";
            txt_currentorderAmount.Clear();
            txt_cutomer.Clear();
            txt_paidamount.Clear();
            txt_Totalpending.Clear();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
         

            for (int i = 0; i < DataGridView1.Rows.Count - 1; i++)
            {
                
                int stockID = Convert.ToInt32(DataGridView1.Rows[i].Cells["Stock_ID"].Value.ToString());
                int orderId = Convert.ToInt32(DataGridView1.Rows[i].Cells["OrderID2"].Value.ToString());
                int MedicineId = Convert.ToInt32(DataGridView1.Rows[i].Cells["productId"].Value.ToString());
                int stock= Convert.ToInt32(DataGridView1.Rows[i].Cells["Stock"].Value.ToString());
                int Quantity = Convert.ToInt32(DataGridView1.Rows[i].Cells["Quantity"].Value.ToString());
                float RetailPrice = float.Parse(DataGridView1.Rows[i].Cells["RetailPrice"].Value.ToString());
                float TpPrice = float.Parse(DataGridView1.Rows[i].Cells["TotalPrice"].Value.ToString());
                float discount = float.Parse(DataGridView1.Rows[i].Cells["Discount"].Value.ToString());
                float TotalAmount = float.Parse(DataGridView1.Rows[i].Cells["TotalAmount"].Value.ToString());
                string power = DataGridView1.Rows[i].Cells["Power"].Value.ToString();
                BL_OrderItem.insertData(orderId, MedicineId, Quantity, RetailPrice, TpPrice, discount, TotalAmount, power,stockID);
                int totalstock=stock-Quantity;
                Bl_stock.updatestock(totalstock, stockID);
               // MessageBox.Show("1 row efeected");

            }
            MessageBox.Show("Submitted Successfully");
            clear();




        }

        private void ddl_productdetail_TextChanged(object sender, EventArgs e)
       {

            if (ddl_productdetail.Text == "System.Data.DataRowView")
            {
            }
            else if (ddl_productdetail.SelectedIndex == -1)
            {
            }
            else
            {
                int ID = Convert.ToInt32(ddl_productdetail.SelectedValue);
                DataTable dt = Bl_stock.selectForOrder(ID);
                AssignValuesToGridView(dt);
            }
        }

        private void btnOrderDetail_Click(object sender, EventArgs e)
        {
            frmDashboard obj = (frmDashboard)this.FindForm();
            string lable = "Order Item Detail";
            obj.orderItem(lable);
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            frmDashboard obj = (frmDashboard)this.FindForm();
            string lable = "Order Detail";
            obj.orderItem(lable);
        }

        
    }
}
      


  
