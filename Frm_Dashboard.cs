using Medical_Store_.BL;
using Medical_Store_.Customer;
using Medical_Store_.Order;
using Medical_Store_.ReturnMedicine;
using Medical_Store_.stock;
using Medical_Store_.wallet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Medical_Store_
{
    public partial class frmDashboard : Form
    {
        public frmDashboard()
        {
            InitializeComponent();
            txt_SearchBox.Visible = false;
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            
                txt_SearchBox.Visible = false;
                flowLayoutPanel1.Visible = true;
                Frm_User_SignUp obj = new Frm_User_SignUp();
                flowLayoutPanel1.Controls.Clear();
                flowLayoutPanel1.Controls.Add(obj);
                panelenable();
            
        }

        private void btnUser_Click(object sender, EventArgs e)
        {


            txt_SearchBox.BackColor = Color.Transparent;
            //  txt_SearchBox.ForeColor=Color.White;
            //    txt_SearchBox.FillColor=Color.Blue;
            txt_SearchBox.Visible = true;
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            DataTable dt = Bl_UserSignUp.getdata();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                frm_User_control obj = new frm_User_control();
                obj.ID = Convert.ToInt32(dt.Rows[i]["User_Id"]);
                obj.Name = dt.Rows[i]["User_Name"].ToString();
                obj.password = dt.Rows[i]["password"].ToString();
                obj.CNIC = dt.Rows[i]["CNIC"].ToString();
                obj.phone = dt.Rows[i]["phone_NO"].ToString();
                obj.address = dt.Rows[i]["Address"].ToString();
                obj.Gender = dt.Rows[i]["Gender"].ToString();
                obj.User_Role = dt.Rows[i]["User_Role"].ToString();
                obj.status = dt.Rows[i]["status"].ToString();
                obj.ImageLocation = Convert.ToString(dt.Rows[i]["ImageLocation"]);
                obj.Email = dt.Rows[i]["Email"].ToString();

                flowLayoutPanel1.Controls.Add(obj);
                panelenable();
            }
            // 
        }
        public void receivedfromusercontrol(int Id, string name, string password, string CNIC, string Phone, string adress, string imagelocation, string gender, string status, string Role, string Email)
        {
            flowLayoutPanel1.Controls.Clear();
            Frm_User_SignUp signUpobj = new Frm_User_SignUp();
            signUpobj.recievedfromdashBoard(Id, name, password, CNIC, Phone, adress, imagelocation, gender, status, Role, Email);
            flowLayoutPanel1.Controls.Add(signUpobj);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            txt_SearchBox.Visible = false;

            flowLayoutPanel1.Visible = false;
            panelenable();
        }


        private void txt_SearchBox_TextChanged(object sender, EventArgs e)
        {

            DataTable dt = Bl_UserSignUp.searchUser(txt_SearchBox.Text);
            if (dt != null)
            {
                flowLayoutPanel1.Visible = true;
                flowLayoutPanel1.Controls.Clear();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    frm_User_control obj = new frm_User_control();
                    obj.ID = Convert.ToInt32(dt.Rows[i]["User_Id"]);
                    obj.Name = dt.Rows[i]["User_Name"].ToString();
                    obj.password = dt.Rows[i]["password"].ToString();
                    obj.CNIC = dt.Rows[i]["CNIC"].ToString();
                    obj.phone = dt.Rows[i]["phone_NO"].ToString();
                    obj.address = dt.Rows[i]["Address"].ToString();
                    obj.Gender = dt.Rows[i]["Gender"].ToString();
                    obj.User_Role = dt.Rows[i]["User_Role"].ToString();
                    obj.status = dt.Rows[i]["status"].ToString();
                    obj.ImageLocation = Convert.ToString(dt.Rows[i]["ImageLocation"]);
                    flowLayoutPanel1.Controls.Add(obj);
                }

            }
            else
            {

            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            txt_SearchBox.Visible = false;
            frm_DistributerDetail obj = new frm_DistributerDetail();

            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Controls.Add(obj);
            panelenable();
        }
        public void receivedfromdistributer()
        {

            frm_NewEntry obj = new frm_NewEntry();
            obj.lbldistributer("Distributer");
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Controls.Add(obj);

        }
        public void distributerEditing(string disID, string disName, string disAdress, string disPhone, string disStatus)
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frm_NewEntry obj = new frm_NewEntry();
            obj.lbldistributer("Distributer");
            obj.receivedFromDistributer(disID, disName, disAdress, disPhone, disStatus);
            flowLayoutPanel1.Controls.Add(obj);
        }
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void distributerdetail()
        {
            frm_DistributerDetail obj = new frm_DistributerDetail();
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Controls.Add(obj);
        }

        private void btn_Company_Click(object sender, EventArgs e)
        {
            txt_SearchBox.Visible = false;
            frm_Company_detail obj = new frm_Company_detail();
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Controls.Add(obj);
            panelenable();
        }
        public void CompanyDetail()
        {
            frm_Company_detail obj = new frm_Company_detail();
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Controls.Add(obj);
        }
        public void receivedfromcompany()
        {

            frm_NewEntry obj = new frm_NewEntry();
            obj.lblcomopany("Company");
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Controls.Add(obj);

        }
        public void companyEditing(int ComID)
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frm_NewEntry obj = new frm_NewEntry();
            obj.lblcomopany("Company");
            obj.receivedFromcommpany(ComID);
            flowLayoutPanel1.Controls.Add(obj);
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frm_LOG obj = new frm_LOG();
            flowLayoutPanel1.Controls.Add(obj);
            panelenable();

        }

        public void receivedfromProduct()
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frm_Product obj = new frm_Product();
            flowLayoutPanel1.Controls.Add(obj);

        }
        public void productEditing(int ID)
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frm_Product obj = new frm_Product();
            obj.productassign(ID);
            flowLayoutPanel1.Controls.Add(obj);
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {

            //    userPictureBox.Image = new Bitmap(UserCredential.picture);
            lbluserName.Text = UserCredential.UserName;
            panel1.Visible = false;
            panelenable();
        }
        public void frmProductDetail()
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frm_Product_Detail obj = new frm_Product_Detail();
            flowLayoutPanel1.Controls.Add(obj);

        }
        private void btn_ProductDetail_Click(object sender, EventArgs e)
        {
            frmProductDetail();
            panelenable();
        }
        public void frm_product()
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frmProduct obj = new frmProduct();
            flowLayoutPanel1.Controls.Add(obj);
        }
        public void receivedfromproduct(int ID)
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            
            frmProductEntry obj = new frmProductEntry();
            obj.recievedfromdashboard(ID);
            flowLayoutPanel1.Controls.Add(obj);

        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            panelenable();
            frm_product();
          
        }
        public void panelenable()
        {
            panel1.Visible = false;
            btnProduct.Visible = false;
            btn_ProductDetail.Visible = false;
            btnStock.Visible = false;
            btnWallet.Visible = false;
            btnOrder.Visible = false;
        }
        public void recievedfromproductentry()
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frmProductEntry obj = new frmProductEntry();
            flowLayoutPanel1.Controls.Add(obj);
        }

        private void btnOthers_Click(object sender, EventArgs e)
        {
            if(panel1.Visible==true)
            {
                panelenable();             
            }
            else
            {
                panel1.Visible = true;
                btnProduct.Visible = true;
                btn_ProductDetail.Visible = true;
                btnStock.Visible = true;
                btnWallet.Visible = true;
                btnOrder.Visible = true;

            }
        }
        public void walet()
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            walletDetail obj = new walletDetail();
            flowLayoutPanel1.Controls.Add(obj);
        }
        public void receivedFromwaletDetail(int waletId,int orderId)
        {

            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            walletEntry obj = new walletEntry();
            if(waletId==0 && orderId==0)
            {

            }
            else
            {
                obj.recievedfromdashboard(waletId, orderId);
            }
            flowLayoutPanel1.Controls.Add(obj);
        }
        private void btnWallet_Click(object sender, EventArgs e)
        {
            panelenable();
            walet();

        }

        public void stock()
        {
            
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frmstock_Detail obj = new frmstock_Detail();
            flowLayoutPanel1.Controls.Add(obj);
        }
        public void recievedfromstockdetail(int id)
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frm_stockEntryGridView obj = new frm_stockEntryGridView();
            //if (id == 0)
            //{              
            //}
            //else
            //{
            //   // obj.receivedfromdashboard(id);
            //}
            flowLayoutPanel1.Controls.Add(obj);
        }
        private void btnStock_Click(object sender, EventArgs e)
        {
            panelenable();
            stock();
        }
        public void order()
        {

            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frm_orderDetailEntry obj = new frm_orderDetailEntry();
            flowLayoutPanel1.Controls.Add(obj);
        }
        public void orderItem(string label)
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();

            frmOrderDetail obj = new frmOrderDetail();
            obj.select(label);
            flowLayoutPanel1.Controls.Add(obj);
        }
        private void btnOrder_Click(object sender, EventArgs e)
        {
            panelenable();
            order();
            
        }
        public void customer()
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frmcustomerDetail obj = new frmcustomerDetail();
            flowLayoutPanel1.Controls.Add(obj);
        }
        public void receivedfromcustomerDetail(int id)
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frmcustomerEntry obj = new frmcustomerEntry();
            if (id == 0)
            {
            }
            else
            {
                obj.receivdFromDashboard(id);
            }
            flowLayoutPanel1.Controls.Add(obj);
        }
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            panelenable();
            customer();
        }
        public void returnMedicine()
        {
            flowLayoutPanel1.Visible=true;
            flowLayoutPanel1.Controls.Clear();
            frm_ReturnMedicineEntry obj =new frm_ReturnMedicineEntry();
            flowLayoutPanel1.Controls.Add(obj);
        }
        public void receivedFromReturnMedicineDetail(int id)
        {
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.Controls.Clear();
            frm_ReturnMedicine obj =new frm_ReturnMedicine();
            if (id == 0)
            {
            }
            else
            {

            }
            flowLayoutPanel1.Controls.Add(obj);
        }
        private void ReturnMedicine_Click(object sender, EventArgs e)
        {
             returnMedicine();
            panelenable();
        }
    }
}

