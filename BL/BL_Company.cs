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
    public static class BL_Company
    {
        public static void insertdataCompany(company com)
        {
            SqlParameter[] prm = new SqlParameter[4];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@comp_Name", com.Name);
            prm[2] = new SqlParameter("@status",com.status);
            prm[3] = new SqlParameter("distributer_Id", com.distrbuterID);
            DataAccess.sp_ExecuteQuery("sp_company",prm);
        }
        public static DataTable selectcompany()
        {
            SqlParameter[] prm=new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt = DataAccess.sp_GetData("sp_company", prm);
            return dt;
            
        }
        public static void UPdateData(company com)
        {
            SqlParameter[] prm = new SqlParameter[5];

            prm[0] = new SqlParameter("@type", "update");
            prm[1] = new SqlParameter("@comp_Name", com.Name);
            prm[2] = new SqlParameter("@status", com.status);
            prm[3] = new SqlParameter("distributer_Id", com.distrbuterID);
            prm[4] = new SqlParameter("@comp_Id", com.ID);
            DataAccess.sp_ExecuteQuery("sp_company", prm);
        }
        public static DataTable specficcompany(int id)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "selectspecific");
            prm[1] = new SqlParameter("@comp_Id",id);
            DataTable dt = DataAccess.sp_GetData("sp_company", prm);
            return dt;
        }
        public static void deletecomp(int Id)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "delete");
            prm[1] = new SqlParameter("@comp_Id", Id);
            DataAccess.sp_ExecuteQuery("sp_company", prm);
        }
        public static DataTable searchcompany(string ComName)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "search");
            prm[1] = new SqlParameter("@comp_Name", ComName);
            DataTable dt = DataAccess.sp_GetData("sp_company", prm);
            return dt;
        }
    }
    public class company
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string status { get; set; }
        public int distrbuterID { get; set; }
    }
}
