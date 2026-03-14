using Medical_Store_.DL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Medical_Store_.BL.BL_Wallet;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Medical_Store_.BL
{
    public static class Bl_stock
    {
        public static void insertData(Stock1 stok)
        {
            SqlParameter[] prm = new SqlParameter[11];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@productId", stok.productId);
            prm[2] = new SqlParameter("@productDetailId", stok.productDetailId) ;
            prm[3] = new SqlParameter("@retailPrice", stok.Retailprice );
            prm[4] = new SqlParameter("@TpPrice", stok.Tp_price );
            prm[5] = new SqlParameter("@stock", stok.stock );
            prm[6] = new SqlParameter("@createdAt", stok.createdAt);
            prm[7] = new SqlParameter("@batchNo", stok.batchNo);
            prm[8] = new SqlParameter("@expiryDate", stok.expiryDate);
            prm[9] = new SqlParameter("@extrapercentage", stok.extraPercentage  );
            prm[10] = new SqlParameter("@remaining", stok.remaining);
            DataAccess.sp_ExecuteQuery("sp_stock", prm);
        }
        public static void updateData(Stock1 stok)
        {
            SqlParameter[] prm = new SqlParameter[12];
            prm[0] = new SqlParameter("@type", "update");
            prm[1] = new SqlParameter("@productId", stok.productId);
            prm[2] = new SqlParameter("@productDetailId", stok.productDetailId) ;
            prm[3] = new SqlParameter("@retailPrice", stok.Retailprice);
            prm[4] = new SqlParameter("@TpPrice", stok.Tp_price);
            prm[5] = new SqlParameter("@stock", stok.stock);
            prm[6] = new SqlParameter("@createdAt", stok.createdAt);
            prm[7] = new SqlParameter("@batchNo", stok.batchNo);
            prm[8] = new SqlParameter("@expiryDate", stok.expiryDate);
            prm[9] = new SqlParameter("@extrapercentage", stok.extraPercentage);
            prm[11] = new SqlParameter("@stockID", stok.stockId);

            DataAccess.sp_ExecuteQuery("sp_stock", prm);
        }
        public static void updatestock(int stock,int ID)
        {
            SqlParameter[] prm = new SqlParameter[3];
            prm[0] = new SqlParameter("@type", "updatestock");
            prm[1] = new SqlParameter("@stock", stock);
            prm[2] = new SqlParameter("@stockID", ID);
            DataAccess.sp_ExecuteQuery("sp_stock", prm);
        }
        public static DataTable selectData()
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt = DataAccess.sp_GetData("sp_stock", prm);
            return dt;
        }
        public static void deleteData(int Id)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "delete");
            prm[1] = new SqlParameter("@stockID", Id);
            DataAccess.sp_ExecuteQuery("sp_stock", prm);
        }
        public static DataTable specificselect(int Id)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "specificselect");
            prm[1] = new SqlParameter("@stockID", Id);
            DataTable dt = DataAccess.sp_GetData("sp_stock", prm);
            return dt;
        }
        public static DataTable selectForOrder(int ID)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "selectForOrder");
            prm[1] = new SqlParameter("@StockId", ID);
            DataTable dt = DataAccess.sp_GetData("sp_stock", prm);
            return dt;
        }
        public static DataTable selectforDDlOrder()
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "selectforDDlOrder");
            DataTable dt = DataAccess.sp_GetData("sp_stock", prm);
            return dt;
        }
    }
    public class Stock1
    {
        public int stockId { get; set; }
        public int productId { get; set; }
        public int productDetailId { get; set; }
        public float Retailprice { get; set; }
        public float Tp_price { get; set; }
        public int stock {get;set;}
        public DateTime createdAt { get; set; }
        public string batchNo { get; set; }
        public DateTime expiryDate { get; set; }
        public float extraPercentage { get; set; }
        public int remaining { get; set; }

    }
}
