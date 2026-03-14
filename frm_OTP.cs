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
    public partial class frm_OTP : Form
    {
        public frm_OTP()
        {
            InitializeComponent();
        }
        public string text;
        string OTP;
        int ID;

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            if (txt_OTP.Text == "")
            {
                MessageBox.Show("Enter OTP");
                txt_OTP.Focus();
            }
            else if (txt_NewPass.Text == "")
            {
                MessageBox.Show("Enter new password");
                txt_NewPass.Focus();
            }
            else
            {
                DataTable dt = Bl_UserSignUp.CheckEmail(text);
                if (dt.Rows.Count > 0)
                {
                    OTP = dt.Rows[0]["OTP"].ToString();
                    ID =Convert.ToInt32( dt.Rows[0]["User_Id"].ToString());
                }
                if (txt_OTP.Text==OTP)
                {
                    if(txt_NewPass.Text==txt_confirmPass.Text)
                    {
                        Bl_UserSignUp.updatepass(txt_NewPass.Text,ID);
                        MessageBox.Show("Password updated successfully");
                        frm_Login log=new frm_Login();
                        log.ShowDialog();   
                    }
                    else
                    {
                        MessageBox.Show("NewPassword and confirmPassword donot match each other");
                    }
                   
                }
                else
                {
                    MessageBox.Show("Enter Correct OTP");
                }
            }
           
        }

        private void frm_OTP_Load(object sender, EventArgs e)
        {

        }
    }
}
