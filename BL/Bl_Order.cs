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
    public static class Bl_Order
    {
        public static int insertData(int custumerId,string walkingcustomer, string status,DateTime orderDate)
        {
            SqlParameter[] prm = new SqlParameter[4];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@customerID", custumerId);
            prm[2] = new SqlParameter("@walkingCustomerName",walkingcustomer);
            prm[3] = new SqlParameter("@orderstatus", status);
         //   prm[4] = new SqlParameter("@orderDate", orderDate);
            int ID=DataAccess.sp_newID("sp_Order", prm);
            return ID;
        }
        public static void updateOrderstatus(string orderstatus,int orderId) 
        {
            SqlParameter[] prm = new SqlParameter[3];
            prm[0] = new SqlParameter("@type", "updateOrderstatus");
            prm[1] = new SqlParameter("@orderStatus", orderstatus);
            prm[2] = new SqlParameter("@orderId", orderId);
            DataAccess.sp_ExecuteQuery("sp_Order", prm);
            
        }
        public static DataTable select()
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt = DataAccess.sp_GetData("sp_order1", prm);
            return dt;
        }
    }
}
