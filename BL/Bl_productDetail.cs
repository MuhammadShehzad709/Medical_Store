using Medical_Store_.DL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Medical_Store_.BL
{
    public static class Bl_productDetail
    {
        public static void insertData(bl_ProductDet prod)
        {
            SqlParameter[] prm = new SqlParameter[5];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@product_Id", prod.product_Id);
            prm[2] = new SqlParameter("@power", prod.power);
            prm[3] = new SqlParameter("@packing", prod.packing);
            prm[4] = new SqlParameter("@producttype", prod.med_Type);
            DataAccess.sp_ExecuteQuery("sp_productDetail", prm);
 

        }
        public static DataTable selectData()
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt = DataAccess.sp_GetData("sp_productDetail", prm);
            return dt;
        }
        public static void updateData(bl_ProductDet prod)
        {
            SqlParameter[] prm = new SqlParameter[6];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@product_Id", prod.product_Id);
            prm[2] = new SqlParameter("@power", prod.power);
            prm[3] = new SqlParameter("@packing", prod.packing);
            prm[4] = new SqlParameter("@producttype", prod.med_Type);
            prm[5] = new SqlParameter("@product_DetailId", prod.ID);
            DataAccess.sp_ExecuteQuery("sp_productDetail", prm);
           
           
        }
        public static void deleteData(int id)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "delete");
            prm[1] = new SqlParameter("@product_DetailId", id);
            DataAccess.sp_ExecuteQuery("sp_productDetail", prm);
        }
        public static DataTable searchData(string text)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "search");
            prm[1] = new SqlParameter("@product_name", text);
            DataTable dt = DataAccess.sp_GetData("sp_productDetail", prm);
            return dt;
        }
        public static DataTable selectforstock()
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "selectforstock");
            DataTable dt = DataAccess.sp_GetData("sp_productDetail", prm);
            return dt;
        }
        public static DataTable selectspecific(int ID)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "specificselect");
            prm[1] = new SqlParameter("@product_DetailId", ID);
            DataTable dt = DataAccess.sp_GetData("sp_productDetail", prm);
            return dt;
        }
        public static DataTable selectforstockgridview(int ID)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "selectforstockgridview");
            prm[1] = new SqlParameter("@product_DetailId", ID);
            DataTable dt = DataAccess.sp_GetData("sp_productDetail", prm);
            return dt;
        }
      


    }
    public class bl_ProductDet
    {
        public int ID { get; set; }
        public int product_Id { get; set; }
     
        public string power { get; set; }
        public string med_Type { get; set; }
      
        public string packing { get; set; }
        public string distributer { get; set; }
    
    }
}

