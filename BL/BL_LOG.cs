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
    public static class BL_LOG
    {
        public static void insertData(int UserID,string message,string UserName,DateTime createdat)
        {
            SqlParameter[] prm = new SqlParameter[5];
            prm[0] = new SqlParameter("@type","insert");
            prm[1]=new SqlParameter("@UserID",UserID);
            prm[2]=new SqlParameter("@Message",message);
            prm[3] = new SqlParameter("@UserName",UserName );
            prm[4] = new SqlParameter("@createAt", createdat);
            DataAccess.sp_ExecuteQuery("sp_LOG",prm);           
        }
        public static DataTable Getdata()
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt = DataAccess.sp_GetData("sp_LOG", prm);
            return dt;
        }
    }
    public class LOG
    {
        public int LOgID { get; set; }  

        public int UserID { get; set; }
        public string Message { get; set; }
        public string UserName { get; set; }
        public string createdAt { get; set; }   

    }
}
