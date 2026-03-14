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
    public static class Bl_ReturnMedicine
    {
        public static void insertData(returnMedicine med)
        {
            SqlParameter[] prm = new SqlParameter[7];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@MedName", med.Name);
            prm[2] = new SqlParameter("@Medprice", med.price);
            prm[3] = new SqlParameter("@MedQuantity", med.Quantity);
            prm[4] = new SqlParameter("@MidTotalPrice", med.TotalPrice);
            prm[5] = new SqlParameter("@power", med.power);
            prm[6] = new SqlParameter("@orderId", med.orderId);
            DataAccess.sp_ExecuteQuery("sp_returnMedicines", prm);
        }
        public  static DataTable GetData()
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt = DataAccess.sp_GetData("sp_returnMedicines", prm);
            return dt;
        }
    }
    public class returnMedicine
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public float price { get; set; }
        public int Quantity { get; set; }
        public float TotalPrice { get; set; }
        public string power { get; set; }
        public int orderId { get; set; }

    }
}
