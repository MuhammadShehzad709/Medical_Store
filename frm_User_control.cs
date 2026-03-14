using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Medical_Store_
{
    public partial class frm_User_control : UserControl
    {
        public frm_User_control()
        {
            InitializeComponent();
        }
        public int ID { get; set; }
        public string Name { get; set; }
        public string password { get; set; }
        public string CNIC { get; set; }
        public string phone { get; set; }
        public string address { get; set; }
        public string ImageLocation { get; set; }
        public DateTime created_at { get; set; }
        public string Gender { get; set; }
        public string User_Role { get; set; }
        public string status { get; set; }
        public DateTime startTime { get; set; }
        public DateTime endTime { get; set; }
        public string Email { get; set; }
        private void frm_User_control_Load(object sender, EventArgs e)
        {

            lbl_Id.Text = ID.ToString();
            txt_Name.Text = Name;
            txt_Address.Text = address;
            txt_CNIC.Text = CNIC;
            if (ImageLocation == "")
            {
            }
            else
            {
                //PictureBox1.Image = new Bitmap(ImageLocation);
            }

        }

       
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            frmDashboard dash_obj = (frmDashboard)this.FindForm();
            dash_obj.receivedfromusercontrol(ID,Name,password,CNIC,phone,address,ImageLocation,Gender,status,User_Role, Email);
        }
        
    }
}
