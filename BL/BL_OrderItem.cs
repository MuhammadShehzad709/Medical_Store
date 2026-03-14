using Medical_Store_.DL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Medical_Store_.BL
{
    public static class BL_OrderItem
    {
        public static void insertData(int orderId,int MedicineId,int Quantity,float RetailPrice,float TpPrice,float discount,float TotalAmount,string power,int stockId)
        {
            //SqlParameter[] prm = new SqlParameter[9];
            //prm[0] = new SqlParameter("@type","insert");
            //prm[1] = new SqlParameter("@orderId",item.orderId);
            //prm[2] = new SqlParameter("@productId",item.MedicineId);
            //prm[3] = new SqlParameter("@quantity",item.Quantity);
            //prm[4] = new SqlParameter("@tpPrice",item.TpPrice);
            //prm[5] = new SqlParameter("@retailPrice",item.RetailPrice);
            //prm[6] = new SqlParameter("@discount",item.discount);
            //prm[7] = new SqlParameter("@totalAmount",item.TotalAmount);
            //prm[8] = new SqlParameter("@Power",item.power);
            SqlParameter[] prm = new SqlParameter[10];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@orderId", orderId);
            prm[2] = new SqlParameter("@productId", MedicineId);
            prm[3] = new SqlParameter("@quantity", Quantity);
            prm[4] = new SqlParameter("@tpPrice", TpPrice);
            prm[5] = new SqlParameter("@retailPrice", RetailPrice);
            prm[6] = new SqlParameter("@discount", discount);
            prm[7] = new SqlParameter("@totalAmount",TotalAmount);
            prm[8] = new SqlParameter("@Power",power);
            prm[9] = new SqlParameter("@StockId", stockId);
            DataAccess.sp_ExecuteQuery("sp_OrderItem", prm);
        }
        public static DataTable selectData()
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt = DataAccess.sp_GetData("sp_OrderItem", prm);
            return dt;
        }
        public static DataTable selectOrderItemForReturnMedicine(int orderId)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "selectOrderItemForReturnMedicine");
            prm[1] = new SqlParameter("@orderId", orderId);
            DataTable dt = DataAccess.sp_GetData("sp_OrderItem", prm);
            return dt;
        }

    }
    public class orderitem
    {
        public int orderitemID { get; set; }
        public int orderId { get; set; }
        public int MedicineId { get; set; }
        public int Quantity { get; set; }
        public float TpPrice { get; set; }
        public float RetailPrice { get; set;}
        public float discount { get; set;}
        public float TotalAmount { get; set;}
        public string power { get; set; }

    }
}
