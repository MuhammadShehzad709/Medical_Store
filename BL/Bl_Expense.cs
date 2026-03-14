using Medical_Store_.DL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical_Store_.BL
{
    public static class Bl_Expense
    {
        public static void inssertData(Expense Exp)
        {
            SqlParameter[] prm = new SqlParameter[5];
            prm[0] = new SqlParameter("@type","insert");
            prm[1] = new SqlParameter("@Expense",Exp.expense);
            prm[2] = new SqlParameter("@ExpenseDate",Exp.Date);
            prm[3] = new SqlParameter("@Expensestatus",Exp.status);
            prm[4] = new SqlParameter("@ExpenseHeadID",Exp.expenseHeadID);
            DataAccess.sp_ExecuteQuery("sp_Expense", prm);

        }
    }
    public class Expense
    {
        public int id;
        public string expense;
        public DateTime Date;
        public string status;
        public int expenseHeadID;
    }
}
