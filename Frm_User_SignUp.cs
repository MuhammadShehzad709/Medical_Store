using Medical_Store_.BL;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Medical_Store_
{
    public partial class Frm_User_SignUp : UserControl
    {
        public Frm_User_SignUp()
        {
            InitializeComponent();
           
             
        }

        DateTime createdNow = DateTime.Now;
        string imagelocation;
        int ID;
        string message;
        int useId=Convert.ToInt32(UserCredential.UserID);
        string UserNam=UserCredential.UserName;
       public bool IsValidEmail(string Email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(Email, pattern);
        }
         
        private void btn_Submit_Click(object sender, EventArgs e)
        {
            // Bl_UserSignUp obj = new Bl_UserSignUp();
            user User = new user();
            if (txt_Name.Text == "")
            {
                MessageBox.Show("please Enter the UserName");
            }
            else if (txt_Password.Text == "")
            {
                MessageBox.Show("please Enter the Password");
            }
            else if (txt_CNIC.Text == "")
            {
                MessageBox.Show("please Enter the CNIC");
            }
            else if (txt_Phone.Text == "")
            {
                MessageBox.Show("please Enter the Phone Number");
            }
            else if (txt_UserRole.Text == "")
            {
                MessageBox.Show("please Enter the UserRole");
            }

            else if (ddl_Gender.Text == "Select Gender")
            {
                MessageBox.Show("Choose the Gender");
            }
            else if (ddl_Status.Text == "Select Activity")
            {
                MessageBox.Show("Choose the Actitvity");
            }
            else if (txt_Email.Text == "")
            {
                MessageBox.Show("please Enter the Email");
            }
            else if(!IsValidEmail(txt_Email.Text))
            {
                MessageBox.Show("plz Enter a Valid Email");
            }
            else if (txt_Address.Text == "")
            {
                MessageBox.Show("please Enter the Adress");
            }
            else if (imagelocation == null)
            {
                MessageBox.Show("Upload the Image");
            }
            else
            {
                if (btn_Submit.Text == "submit")
                {
                    lbl_User.Text = "User SignUp";
                    User.User_Name = txt_Name.Text;
                    User.password = txt_Password.Text;
                    User.CNIC = txt_CNIC.Text;
                    User.phone_No = txt_Phone.Text;
                    User.address = txt_Address.Text;
                    User.ImageLocation = imagelocation;
                    User.created_at = createdNow;
                    User.Gender = ddl_Gender.Text;
                    User.User_Role = txt_UserRole.Text;
                    User.status = ddl_Status.Text;
                    User.startTime = createdNow;
                    User.endTime = createdNow;
                    User.Email = txt_Email.Text;
                    message = "New User '" + txt_Name.Text + "' is added by";
                    BL_LOG.insertData(useId, message, UserNam, createdNow);
                    Bl_UserSignUp.saveData(User);

                    MessageBox.Show("inserted successfully");
                }
                else
                {
                    lbl_User.Text = "Update User";
                    User.Usr_ID = ID;
                    User.User_Name = txt_Name.Text;
                    User.password = txt_Password.Text;
                    User.CNIC = txt_CNIC.Text;
                    User.phone_No = txt_Phone.Text;
                    User.address = txt_Address.Text;
                    User.ImageLocation = imagelocation;
                    //  User.created_at = createdNow;
                    User.Gender = ddl_Gender.Text;
                    User.User_Role = txt_UserRole.Text;
                    User.status = ddl_Status.Text;
                    User.Email = txt_Email.Text;
                    // User.startTime = createdNow;
                    // User.endTime = createdNow;
                    btn_Submit.Text = "submit";
                    //     lbl_signUP.Text = "SignUP";
                    message = "User '" + txt_Name.Text + "' is updated by";
                    BL_LOG.insertData(useId, message, UserNam, createdNow);
                    Bl_UserSignUp.updateData(User);
                    MessageBox.Show("updated successfully");
                }


                clear();
            }
        }

        public void clear()
        {
            txt_Name.Clear();
            txt_Password.Clear();
            txt_CNIC.Clear();
            txt_Phone.Clear();
            txt_Address.Clear();
            ddl_Status.Text = "";
            ddl_Gender.Text = "";
            txt_UserRole.Clear();
          //  pictureBox.Image= new Bitmap("C:\\Users\\DELL\\Desktop\\Icons");
           // imagelocation = null;
            pictureBox.Image = null;
            txt_Email.Clear();

        }

        private void Frm_User_SignUp_Load(object sender, EventArgs e)
        {

        }
        public void recievedfromdashBoard(int Id, string name, string password, string CNIC, string Phone, string adress, string EmageLocation, string gender, string status, string Role,string Emial)
        {
            ID = Id;
            txt_Name.Text = name;
            txt_Password.Text= password;
            txt_CNIC.Text= CNIC;
            txt_Phone.Text= Phone;
            txt_UserRole.Text= Role;
            txt_Address.Text= adress;
            ddl_Gender.Text=gender;
            ddl_Status.Text= status;
            if(EmageLocation != "")
            {
                imagelocation = EmageLocation;
               // pictureBox.Image = new Bitmap(imagelocation);
            }
            txt_Email.Text = Emial;
            user User=new user();
            btn_Submit.Text = "update Now";
        //    lbl_signUP.Text = "Update Record";
            
        }

        private void pictureBox_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            if (op.ShowDialog() == DialogResult.OK)
            {
                imagelocation = op.FileName;
                pictureBox.Image = new Bitmap(imagelocation);
            }
        }

      
    }
}
