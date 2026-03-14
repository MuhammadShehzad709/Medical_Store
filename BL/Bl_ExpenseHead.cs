using Medical_Store_.DL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical_Store_.BL
{
    public static class Bl_ExpenseHead
    {
        public static void insertData(string ExpenseHead, string status)
        {
            SqlParameter[] prm = new SqlParameter[3];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@ExpenseHead",ExpenseHead);
            prm[2] = new SqlParameter("@ExpenseHeadstatus",status);
            DataAccess.sp_ExecuteQuery("sp_ExpenseHead", prm);
        }
    }
    
}
