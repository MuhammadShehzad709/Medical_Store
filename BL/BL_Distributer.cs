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
    public static class BL_Distributer
    {
        public static void exec(Distributer dist)
        {
            SqlParameter[] prm = new SqlParameter[5];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@distributer_Name",dist.Name);
            prm[2] = new SqlParameter("@phone_No", dist.Phone);
            prm[3] = new SqlParameter("@Adress",dist.Adress);
            prm[4] = new SqlParameter("@status", dist.status);
            DataAccess.sp_ExecuteQuery("sp_distributer", prm);

        }
        public static DataTable dis_Getdata()
        {
            SqlParameter[] prm=new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt= DataAccess.sp_GetData("sp_distributer", prm);
            return dt;
        }
        public static void UPdateData(Distributer dist)
        {
            SqlParameter[] prm = new SqlParameter[6];
             
            prm[0] = new SqlParameter("@type", "update");
            prm[1] = new SqlParameter("@distributer_Name", dist.Name);
            prm[2] = new SqlParameter("@phone_No", dist.Phone);
            prm[3] = new SqlParameter("@Adress", dist.Adress);
            prm[4] = new SqlParameter("@status", dist.status);
            prm[5]=new SqlParameter("@distributer_Id",dist.Id);
            DataAccess.sp_ExecuteQuery("sp_distributer", prm);
        }
        public static DataTable searchDistributer(string DisName)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "search");
            prm[1] = new SqlParameter("@distributer_Name", DisName);
            DataTable dt = DataAccess.sp_GetData("sp_distributer", prm);
            return dt;
        }
        public static void deleteDistributer(int Id)
        {
            SqlParameter[] prm=new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "delete");
            prm[1] = new SqlParameter("@distributer_Id", Id);
            DataAccess.sp_ExecuteQuery("sp_distributer", prm);
        }
    }
    public class Distributer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public  string Phone { get; set; }
        public string Adress { get; set; }
        public string status { get; set; }
    }
}
