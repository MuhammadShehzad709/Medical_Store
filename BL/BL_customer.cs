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
    public static class BL_customer
    {
        public static void insertData(blcustomer cust)
        {
            SqlParameter[] prm=new SqlParameter[5];
            prm[0] = new SqlParameter("@type","insert");
            prm[1] = new SqlParameter("@customer_name", cust.CustomerName);
            prm[2] = new SqlParameter("@CNIC", cust.CNIC);
            prm[3] = new SqlParameter("@contact", cust.contact);
            prm[4] = new SqlParameter("@address", cust.adress);
            DataAccess.sp_ExecuteQuery("sp_customer", prm);
        }
        public static void updateData(blcustomer cust)
        {

            SqlParameter[] prm = new SqlParameter[6];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@customer_name", cust.CustomerName);
            prm[2] = new SqlParameter("@CNIC", cust.CNIC);
            prm[3] = new SqlParameter("@contact", cust.contact);
            prm[4] = new SqlParameter("@address", cust.adress);
            prm[5] = new SqlParameter("@customerId", cust.ID);
            DataAccess.sp_ExecuteQuery("sp_customer", prm);
        }
        public static  DataTable selectData()
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt = DataAccess.sp_GetData("sp_customer", prm);
            return dt;
            
        }
        public static DataTable selectspecific(int ID)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "selectspecific");
            prm[1] = new SqlParameter("@customerId", ID);
            DataTable dt = DataAccess.sp_GetData("sp_customer", prm);
            return dt;
        }
        public static void Delete(int ID)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "delete");
            prm[1] = new SqlParameter("@customerId", ID);
            DataAccess.sp_ExecuteQuery("sp_customer", prm);           
        }
        public static DataTable search(string Name)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "search");
            prm[1] = new SqlParameter("@customer_name", Name);
            DataTable dt = DataAccess.sp_GetData("sp_customer", prm);
            return dt;
        }

    }

    public class blcustomer
    {
        public int ID { get; set; }
        public string CustomerName { get; set; }
        public string contact { get; set; }
        public string CNIC { get; set; }
        public string adress { get; set; }
    }
}
