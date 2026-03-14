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
    public static class Bl_Product
    {
        public static void insertData(product prod)
        {
            SqlParameter[] prm = new SqlParameter[4];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@product_name", prod.medicine);
            prm[2] = new SqlParameter("@Formula", prod.Formula);
            prm[3] = new SqlParameter("@company_Id", prod.comp_ID);
            DataAccess.sp_ExecuteQuery("sp_product", prm);

        }
        public static DataTable selectData()
        {
            SqlParameter[] prm= new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt = DataAccess.sp_GetData("sp_product", prm);
            return dt;
        }
        public static DataTable selectspecific(int id)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "specificselect");
            prm[1] = new SqlParameter("@product_Id", id);
            DataTable dt = DataAccess.sp_GetData("sp_product", prm);
            return dt;
        }
        public static void updateData(product prod)
        {
            SqlParameter[] prm = new SqlParameter[5];
            prm[0] = new SqlParameter("@type", "update");
            prm[1] = new SqlParameter("@product_name", prod.medicine);
            prm[2] = new SqlParameter("@Formula", prod.Formula);
            prm[3] = new SqlParameter("@company_Id", prod.comp_ID);
            prm[4]=new SqlParameter("@product_Id", prod.ID);
            DataAccess.sp_ExecuteQuery("sp_product", prm);
        }
        public static void deleteproduct(int Id)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "delete");
            prm[1] = new SqlParameter("@product_Id", Id);
            DataAccess.sp_ExecuteQuery("sp_product", prm);
        }
        public static DataTable searchproduct(string name)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "search");
            prm[1] = new SqlParameter("@product_name", name);
            DataTable dt = DataAccess.sp_GetData("sp_product", prm);
            return dt;
        }
    }
    public class product
    {
        public int ID { get; set; }
        public string medicine { get; set; }
        public string Formula { get; set; }
        public int comp_ID { get; set; }

    }
}
