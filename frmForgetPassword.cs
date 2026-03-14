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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Medical_Store_
{
    public partial class frmForgetPassword : Form
    {
        public frmForgetPassword()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }
        int userID;

       
        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            if(txt_email.Text=="")
            {
                MessageBox.Show("plz Enter Email");
            }
            else
            {
              
                DataTable dt = Bl_UserSignUp.CheckEmail(txt_email.Text);
                string email = "null";

                if (dt.Rows.Count > 0)
                {
                    email = dt.Rows[0]["Email"].ToString();
                    userID = Convert.ToInt32(dt.Rows[0]["User_Id"].ToString());
                }
                if (txt_email.Text == email )
                {
                    string emailFrom = "jasoos336@gmail.com";
                    string subject = "OTP";
                    string OTPGenerate = OTP_generator.OTPgenerate();
                    string OTP="Your OTP is '"+OTPGenerate+"' Dont share it with any one";
                    SendEmail.Emailsend(emailFrom,txt_email.Text,subject,OTP);
                    Bl_UserSignUp.updateOTP(OTPGenerate, userID);
                    frm_OTP obj=new frm_OTP();
                    obj.text=txt_email.Text;
                    obj.ShowDialog();
                    this.Close();
                    
                }
                else
                {
                    MessageBox.Show("Wrong Email");
                }
            }
        }

        private void frmForgetPassword_Load(object sender, EventArgs e)
        {

        }
    }
}
