using Medical_Store_.DL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical_Store_.BL
{
    public static class BL_Wallet
    {
        public static void insertData(classwallet walet)
        {
            SqlParameter[] prm = new SqlParameter[9];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@customerId", walet.custumerID);
            prm[2] = new SqlParameter("@distributerId", walet.distributerId);
            prm[3] = new SqlParameter("@orderId", walet.orderId);
            prm[4] = new SqlParameter("@totalAmount", walet.totalAmount);
            prm[5] = new SqlParameter("@paidamount", walet.paidAmount);
            prm[6] = new SqlParameter("@remainingAmount", walet.remainingAmount);
            prm[7] = new SqlParameter("@returnAmount", walet.returnAmount);
            prm[8] = new SqlParameter("@createdAt", walet.createdAt);
            DataAccess.sp_ExecuteQuery("sp_wallet", prm);
        }
        public static void updateData(classwallet walet)
        {
            SqlParameter[] prm = new SqlParameter[10]; 
            prm[0] = new SqlParameter("@type", "update");
            prm[1] = new SqlParameter("@customerId", walet.custumerID);
            prm[2] = new SqlParameter("@distributerId", walet.distributerId);
            prm[3] = new SqlParameter("@orderId", walet.orderId);
            prm[4] = new SqlParameter("@totalAmount", walet.totalAmount);
            prm[5] = new SqlParameter("@paidamount", walet.paidAmount);
            prm[6] = new SqlParameter("@remainingAmount", walet.remainingAmount);
            prm[7] = new SqlParameter("@createdAt", walet.createdAt);
            prm[8] = new SqlParameter("@returnAmount", walet.returnAmount);
            prm[9] = new SqlParameter("@waletId", walet.waletId);
          
            DataAccess.sp_ExecuteQuery("sp_wallet", prm);
        }
        public static DataTable selectData()
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt = DataAccess.sp_GetData("sp_wallet", prm);
            return dt;
        }
        public static DataTable specificselect(int waletId)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "specificselect");
            prm[1] = new SqlParameter("@waletId", waletId);
            DataTable dt = DataAccess.sp_GetData("sp_wallet", prm);
            return dt;
        }
        public static DataTable selectspecificWaletForReturnMedicine(int orderId)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "selectspecificWaletForReturnMedicine");
            prm[1] = new SqlParameter("@orderId", orderId);
            DataTable dt = DataAccess.sp_GetData("sp_wallet", prm);
            return dt;
        }
        public static DataTable specificselectformessageBox(int waletId)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "specificselectformessageBox");
            prm[1] = new SqlParameter("@waletId", waletId);
            DataTable dt = DataAccess.sp_GetData("sp_wallet", prm);
            return dt;
        }
        public static void deleteData(int Id)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "delete");
            prm[1] = new SqlParameter("@waletId", Id);
            DataAccess.sp_GetData("sp_wallet", prm);
        }
        public static DataTable selectPendingAmountforcustomer(int customerID)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "selectPendingAmountforcustomer");
            prm[1] = new SqlParameter("@customerId", customerID);
            DataTable dt = DataAccess.sp_GetData("sp_wallet", prm);
            return dt;
        }
        public static DataTable selectPendingAmountfordistributer(int customerID)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "selectPendingAmountfordistributer");
            prm[1] = new SqlParameter("@distributerId", customerID);
            DataTable dt = DataAccess.sp_GetData("sp_wallet", prm);
            return dt;
        }
        public class classwallet
        {
            public int waletId { get; set; }
            public int custumerID { get; set; }
            public int distributerId { get; set; }
            public int orderId { get; set; }
            public float totalAmount { get; set; }
            public float paidAmount { get; set; }
            public float remainingAmount { get; set; }
            public DateTime createdAt { get; set; }
            public float returnAmount { get; set; }
        }
    }
}
