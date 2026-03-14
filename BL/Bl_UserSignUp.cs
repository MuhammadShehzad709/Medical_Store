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
    public static class Bl_UserSignUp
    {
        public static void saveData(user User)
        {
            SqlParameter[] prm = new SqlParameter[14];
            prm[0] = new SqlParameter("@type", "insert");
            prm[1] = new SqlParameter("@User_Name", User.User_Name);
            prm[2] = new SqlParameter("@password", User.password);
            prm[3] = new SqlParameter("@CNIC", User.CNIC);
            prm[4] = new SqlParameter("@phone_NO", User.phone_No);
            prm[5] = new SqlParameter("@Address", User.address);
            prm[6] = new SqlParameter("@ImageLocation", User.ImageLocation);
            prm[7] = new SqlParameter("@created_At", User.created_at);
            prm[8] = new SqlParameter("@Gender", User.Gender);
            prm[9] = new SqlParameter("@User_Role", User.User_Role);
            prm[10] = new SqlParameter("@status", User.status);
            prm[11] = new SqlParameter("@startTime", User.startTime);
            prm[12] = new SqlParameter("@EndTime", User.endTime);
            prm[13]=new SqlParameter("@Email",User.Email);
            DataAccess.sp_ExecuteQuery("sp_UserN", prm);
        }
        public static DataTable getdata()
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@type", "select");
            DataTable dt = DataAccess.sp_GetData("sp_UserN", prm);
            return dt;
        }
        public static void updateData(user User)
        {
            SqlParameter[] prm = new SqlParameter[12];
            prm[0] = new SqlParameter("@type", "update");
            prm[1] = new SqlParameter("@User_Name", User.User_Name);
            prm[2] = new SqlParameter("@password", User.password);
            prm[3] = new SqlParameter("@CNIC", User.CNIC);
            prm[4] = new SqlParameter("@phone_NO", User.phone_No);
            prm[5] = new SqlParameter("@Address", User.address);
            prm[6] = new SqlParameter("@ImageLocation", User.ImageLocation);
        //    prm[7] = new SqlParameter("@created_At", User.created_at);
            prm[7] = new SqlParameter("@Gender", User.Gender);
            prm[8] = new SqlParameter("@User_Role", User.User_Role);
            prm[9] = new SqlParameter("@status", User.status);
            prm[10] = new SqlParameter("@User_Id", User.Usr_ID);
            prm[11] = new SqlParameter("@Email", User.Email);
            //   prm[11] = new SqlParameter("@startTime", User.startTime);
            //    prm[12] = new SqlParameter("@EndTime", User.endTime);
            DataAccess.sp_ExecuteQuery("sp_UserN", prm);
        }
        public static DataTable searchUser(string UserName)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "search");
            prm[1] = new SqlParameter("@User_Name", UserName);
            DataTable dt = DataAccess.sp_GetData("sp_UserN", prm);
            return dt;
        }

        public static DataTable CheckEmail(string Email)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@type", "checkemail");
            prm[1] = new SqlParameter("@Email", Email);
             DataTable dt= DataAccess.sp_GetData("sp_UserN", prm);
            return dt;
        }

        public static DataTable CheckPass(string Email,string pass)
        {
            SqlParameter[] prm = new SqlParameter[3];
            prm[0] = new SqlParameter("@type", "checkPassword");
            prm[1] = new SqlParameter("@Email", Email);
            prm[2] = new SqlParameter("@Password", pass);
            return DataAccess.sp_GetData("sp_UserN", prm);
        }
        public static void updateOTP(string OTP,int ID)
        {
            SqlParameter[] prm=new SqlParameter[3];
            prm[0] = new SqlParameter("@type", "otpupdate");
            prm[1] = new SqlParameter("@OTP", OTP);
            prm[2] = new SqlParameter("@User_Id",ID);
            DataAccess.sp_ExecuteQuery("sp_UserN", prm);
        }
        public static void updatepass(string pass, int ID)
        {
            SqlParameter[] prm = new SqlParameter[3];
            prm[0] = new SqlParameter("@type", "passupdate");
            prm[1] = new SqlParameter("@password", pass);
            prm[2] = new SqlParameter("@User_Id", ID);
            DataAccess.sp_ExecuteQuery("sp_UserN", prm);
        }
    }
   public class user
    
    
    {
        public int Usr_ID { get; set; }
        public string User_Name { get; set; }
        public string password { get; set; }
        public string CNIC { get; set; }
        public string phone_No { get; set; }
        public string address { get; set; }
        public string ImageLocation { get; set; }
        public DateTime created_at { get; set; }
        public string Gender { get; set; }
        public string User_Role { get; set; }
        public string status { get; set; }
        public DateTime startTime { get; set; }
        public DateTime endTime { get; set; }
        public string Email { get; set; }
        public string OTP { get; set; }
    }
}
