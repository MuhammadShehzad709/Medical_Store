using Medical_Store_.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Medical_Store_
{
    public partial class frm_Login : Form
    {
        public frm_Login()
        {
            InitializeComponent();
        }

     
        private void btn_Close_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {
            if(txt_Email.Text =="")
            {
                MessageBox.Show("Please Enter Email");
                txt_Email.Focus();

            }
            else if (txt_Password.Text =="")
            {
                MessageBox.Show("Please Enter Password");
                txt_Password.Focus();
            }
            else
            {
                if(!this.txt_Email.Text.Contains("@") || !this.txt_Email.Text.Contains("."))
                {
                    MessageBox.Show("Enter Proper Email");
                }
                else
                {

                   DataTable Email_Dt =  Bl_UserSignUp.CheckEmail(txt_Email.Text);
                   DataTable Pass_Dt =  Bl_UserSignUp.CheckPass(txt_Email.Text,txt_Password.Text);
                    string email = "null";
                    string pass = "null";
                    if(Email_Dt.Rows.Count > 0)
                    {
                        email = Email_Dt.Rows[0]["Email"].ToString();
                    }
                    if(Pass_Dt.Rows.Count >0)
                    {
                        pass = Pass_Dt.Rows[0]["Password"].ToString();
                    }
                    if(txt_Email.Text == email && txt_Password.Text == pass)
                    {
                        UserCredential.UserID = Email_Dt.Rows[0]["User_Id"].ToString();
                        UserCredential.UserName = Email_Dt.Rows[0]["User_Name"].ToString();
                        UserCredential.UserROle= Email_Dt.Rows[0]["User_Role"].ToString();
                        UserCredential.picture = Email_Dt.Rows[0]["ImageLocation"].ToString();
                        frmDashboard obj = new frmDashboard();
                        obj.ShowDialog();
                        this.Close();
                    }
                    else if (email == "null" || pass=="null")
                    { 
                        if(email == "null")
                        {
                            MessageBox.Show("Email Is Wrong");
                        
                        }
                        else if(pass =="null")
                        {
                            MessageBox.Show("Password Wrong");
                        }

                    
                    }
             
                }
                




            }
        }

        private void btnForgot_Click(object sender, EventArgs e)
        {
            frmForgetPassword obj=new frmForgetPassword();
            obj.ShowDialog();
            this.Close();
        }
    }
}
