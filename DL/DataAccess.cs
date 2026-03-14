using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical_Store_.DL
{
    public class DataAccess
    {
            static SqlConnection conn = new SqlConnection("data source=DESKTOP-0G1TOF8\\SQLEXPRESS;initial catalog= store;integrated security=true");
        public static DataTable GetData(string query)
        {
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public static void ExecuteQuery(string query)
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public static DataTable sp_GetData(string query, SqlParameter[] prm)
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddRange(prm);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public static void sp_ExecuteQuery(string query, SqlParameter[] prm)
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddRange(prm);            
                conn.Open();
                cmd.ExecuteNonQuery();//yaha pe masla aa rha hy wo next time check karoga 
                conn.Close();
            

        }
        public static int sp_newID(string query, SqlParameter[] prm)
        {
            int newOrderId;
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddRange(prm);
            SqlParameter outputIdPrm = new SqlParameter("@NewOrderID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outputIdPrm);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            // Retrieve the new ID
            newOrderId = (int)cmd.Parameters["@NewOrderID"].Value;
            return newOrderId;
        }
    }

}

        
    

