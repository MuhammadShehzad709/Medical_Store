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
    public partial class frm_NewEntry : UserControl
    {
        public frm_NewEntry()
        {
            InitializeComponent();
            distributerincompany();
        }
        Distributer dist=new Distributer();
        company comp=new company();
        DateTime createdNow = DateTime.Now;
        string message;
        int useId = Convert.ToInt32(UserCredential.UserID);
        string UserNam = UserCredential.UserName;
        public void distributerincompany()
        {
            DataTable ds = BL_Distributer.dis_Getdata();
            ddl_distributer.DataSource = ds;
            ddl_distributer.DisplayMember = "distributer_Name";
            ddl_distributer.ValueMember = "distributer_Id";
        }

        private void frm_distributer_Load(object sender, EventArgs e)
        {
            if (lbl_presentation.Text == "Distributer")
            {
                txt_Adress.Visible = true;
                txt_Phone.Visible = true;
                label1.Visible = true;
                label4.Visible = true;
                ddl_distributer.Visible = false;
                label5.Visible = false;
            }
            else
            {
              //  distributerincompany();
                txt_Adress.Visible = false;
                txt_Phone.Visible = false;
                label1.Visible = false;
                label4.Visible = false;
                ddl_distributer.Visible = true;
                label5.Visible = true;
            }
        }


        private void btn_Submit_Click(object sender, EventArgs e)
        {
            if (lbl_presentation.Text == "Distributer")
            {
                txt_Adress.Visible = true;
                txt_Phone.Visible = true;
                label1.Visible = true;
                label4.Visible = true;
                ddl_distributer.Visible = false;
                label5.Visible = false;
                if (txt_Name.Text == "")
                {
                    MessageBox.Show("Please Enter The Name");
                }
                else if (txt_Phone.Text == "")
                {
                    MessageBox.Show("Please Enter The Phone Number");
                }
                else if (txt_Adress.Text == "")
                {
                    MessageBox.Show("Please Enter The Address");
                }
                else if (ddl_status.Text == "Choose Status")
                {
                    MessageBox.Show("Please Enter The Address");
                }
                else
                {



                    if (btn_Submit.Text == "Submit")

                    {
                        dist.Name = txt_Name.Text;
                        dist.Phone = txt_Phone.Text;
                        dist.Adress = txt_Adress.Text;
                        dist.status = ddl_status.Text;
                        message = "New Distributer '" + txt_Name.Text + "' is added by";
                        BL_LOG.insertData(useId, message, UserNam, createdNow);
                        BL_Distributer.exec(dist);
                        MessageBox.Show("inserted successfully");
                        clear();
                        frmDashboard dash = (frmDashboard)this.FindForm();
                        dash.distributerdetail();

                    }
                    else
                    {
                        dist.Id = Convert.ToInt32(lbl_Id.Text);
                        dist.Name = txt_Name.Text;
                        dist.Phone = txt_Phone.Text;
                        dist.Adress = txt_Adress.Text;
                        dist.status = ddl_status.Text;
                        BL_Distributer.UPdateData(dist);
                        message = "Distributer '" + txt_Name.Text + "' is updated by";
                        BL_LOG.insertData(useId, message, UserNam, createdNow);
                        btn_Submit.Text = "Submit";
                        MessageBox.Show("Updated successfully");
                        clear();
                        frmDashboard dash = (frmDashboard)this.FindForm();
                        dash.distributerdetail();

                    }
                }
            }
            else
            {
                txt_Adress.Visible = false;
                txt_Phone.Visible = false;
                label1.Visible = false;
                label4.Visible = false;
                ddl_distributer.Visible = true;
                label5.Visible = true;
                if (txt_Name.Text == "")
                {
                    MessageBox.Show("Please Enter The Name");
                }
                else if (ddl_distributer.Text == "")
                {
                    MessageBox.Show("Please Enter The Distributer");
                }

                else if (ddl_status.Text == "Choose Status")
                {
                    MessageBox.Show("Please Enter The Activity");
                }
                else
                {


                    if (btn_Submit.Text == "Submit")
                    {

                        comp.Name = txt_Name.Text;
                        comp.status = ddl_status.Text;
                        comp.distrbuterID = Convert.ToInt32(ddl_distributer.SelectedValue.ToString());

                        message = "New Company '" + txt_Name.Text + "' is added by";
                        BL_LOG.insertData(useId, message, UserNam, createdNow);
                        BL_Company.insertdataCompany(comp);
                        MessageBox.Show("inserted successfully");
                        clear();
                        frmDashboard dash = (frmDashboard)this.FindForm();
                        dash.CompanyDetail();
                    }
                    else
                    {
                        comp.ID = Convert.ToInt32(lbl_Id.Text);
                        comp.Name = txt_Name.Text;
                        comp.status = ddl_status.Text;
                        comp.distrbuterID = Convert.ToInt32(ddl_distributer.SelectedValue.ToString());
                        message = "Distributer '" + txt_Name.Text + "' is updated by";
                        BL_LOG.insertData(useId, message, UserNam, createdNow);
                        BL_Company.UPdateData(comp);
                        MessageBox.Show("Updated successfully");
                        clear();
                        frmDashboard dash = (frmDashboard)this.FindForm();
                        dash.CompanyDetail();
                    }
                }


            }
      
        }
        public void receivedFromDistributer(string ID,string Name,string Adress,string Phone,string Status)
        {
            lbl_Id.Text = ID ;
            txt_Name.Text = Name;
            txt_Adress.Text= Adress;
            txt_Phone.Text = Phone;
            ddl_status.Text = Status;
            btn_Submit.Text = "Update";

        }
        public void receivedFromcommpany(int ID)
        {
            DataTable dt = BL_Company.specficcompany(ID);
            lbl_Id.Text =Convert.ToString( ID);
            txt_Name.Text = dt.Rows[0]["comp_Name"].ToString();
            ddl_status.Text =dt.Rows[0]["status"].ToString();
            ddl_distributer.Text= dt.Rows[0]["distributer_Name"].ToString();
            btn_Submit.Text = "Update";

        }
        public void clear()
        {
            lbl_Id.Text="";
            txt_Name.Clear();
            txt_Phone.Clear();
            txt_Adress.Clear();
            ddl_distributer.Text = "";
        }
       public void lbldistributer(string text)
        {
            lbl_presentation.Text = text;
        }
        public void lblcomopany(string  text)
        {
            lbl_presentation.Text= text;
        }

    }
}
