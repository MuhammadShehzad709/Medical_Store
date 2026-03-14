using Medical_Store_.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Medical_Store_.BL.BL_Wallet;

namespace Medical_Store_.ReturnMedicine
{
    public partial class frm_ReturnMedicineEntry : UserControl
    {
        public frm_ReturnMedicineEntry()
        {
            InitializeComponent();
        }
        float returnAmount = 0;
        int customerId;
        int  OrderId;
        private void frm_ReturnMedicineEntry_Load(object sender, EventArgs e)
        {

        }

        private void btnNewEntry_Click(object sender, EventArgs e)
        {
            frmDashboard obj = (frmDashboard)this.FindForm();
            int id = 0;
            obj.receivedFromReturnMedicineDetail(id);
        }

        private void txtOrderId_TextChanged(object sender, EventArgs e)
        {
            if(txtOrderId.Text=="")
            {

            }
            else
            {
                OrderId = Convert.ToInt32(txtOrderId.Text);
                DataTable dt=BL_OrderItem.selectOrderItemForReturnMedicine(OrderId);
                DataGridView1.DataSource = dt;
                DataTable wl1 = BL_Wallet.selectspecificWaletForReturnMedicine(OrderId);
                customerId = Convert.ToInt32(wl1.Rows[0]["customerId"].ToString());
                DataTable wl2=BL_Wallet.selectPendingAmountforcustomer(customerId);
                string pendingAmount = wl2.Rows[0]["pendingAmount"].ToString();
                txtpendingAmount.Text = pendingAmount;
                

            }
        }

        private void DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex==0 && e.RowIndex>=0)
            {
                DataGridViewRow row = DataGridView1.Rows[e.RowIndex];
                float totalAmount = 0;
                float percent;
                int quantity = Convert.ToInt32(row.Cells["quantity"].Value.ToString());
                float discount=float.Parse(row.Cells["discount"].Value.ToString());
                float TpPrice= float.Parse(row.Cells["TpPrice"].Value.ToString());
                int returnQuantity = Convert.ToInt32(row.Cells["ReturnQuantity"].Value.ToString());
                if(quantity<returnQuantity)
                {
                    MessageBox.Show("You cant Enter more amount than ");
                }
                else
                {
                    percent = discount / 100;
                    float discountpercent = (TpPrice * returnQuantity) * percent;
                    totalAmount  =(TpPrice*returnQuantity)-discountpercent;
                    returnAmount += totalAmount;
                    row.Cells["TotalAmount"].Value=totalAmount.ToString();
                    MessageBox.Show("success");
                    txt_RetrunAmount.Text=returnAmount.ToString();
                }
               
            }
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex==2)
            {
                if(e.RowIndex>=0)
                {
                    DataGridView1.Rows.RemoveAt(e.RowIndex);
                    MessageBox.Show("deleted");
                }
               
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            foreach (DataGridViewRow row in DataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                returnMedicine med = new returnMedicine();
               int orderItemId = Convert.ToInt32((row.Cells["orderItemId"].Value.ToString()));
                med.Name = row.Cells["product_name"].Value.ToString();
                med.price = float.Parse(row.Cells["TpPrice"].Value.ToString());
                med.Quantity = Convert.ToInt32(row.Cells["ReturnQuantity"].Value.ToString());
                med.TotalPrice = float.Parse(row.Cells["TotalAmount"].Value.ToString());
                med.power = row.Cells["Power1"].Value.ToString();
                med.orderId = Convert.ToInt32(row.Cells["orderId"].Value.ToString());
                int stockId= Convert.ToInt32(row.Cells["StockId"].Value.ToString());
                DataTable dt = Bl_stock.specificselect(stockId);
                int remainingstock = Convert.ToInt32(dt.Rows[0]["remaining"].ToString());
                Bl_ReturnMedicine.insertData(med);
                int totalremaining=med.Quantity+remainingstock;
                Bl_stock.updatestock(totalremaining, stockId);
             
            }
            classwallet obj = new classwallet();
            obj.custumerID = customerId ;
            obj.distributerId = 0;
            obj.orderId = OrderId;
            obj.totalAmount = 0;
            obj.paidAmount = 0;
            obj.remainingAmount = 0;
            obj.returnAmount = float.Parse(txt_RetrunAmount.Text);
            obj.createdAt = DateTime.Now;
            BL_Wallet.insertData(obj);
        }
    }
}
