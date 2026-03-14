namespace Medical_Store_.wallet
{
    partial class walletEntry
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.ddl_distributer = new System.Windows.Forms.ComboBox();
            this.ddl_customer = new System.Windows.Forms.ComboBox();
            this.btnsubmit = new Guna.UI2.WinForms.Guna2Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_PaidAmount = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_TotalAmount = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_RemainngAmount = new Guna.UI2.WinForms.Guna2TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lbl_waletID = new System.Windows.Forms.Label();
            this.lblpresentation = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ddl_OrdeStatus = new System.Windows.Forms.ComboBox();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.ddl_OrdeStatus);
            this.guna2Panel1.Controls.Add(this.ddl_distributer);
            this.guna2Panel1.Controls.Add(this.ddl_customer);
            this.guna2Panel1.Controls.Add(this.btnsubmit);
            this.guna2Panel1.Controls.Add(this.label7);
            this.guna2Panel1.Controls.Add(this.label9);
            this.guna2Panel1.Controls.Add(this.label6);
            this.guna2Panel1.Controls.Add(this.label2);
            this.guna2Panel1.Controls.Add(this.label3);
            this.guna2Panel1.Controls.Add(this.label4);
            this.guna2Panel1.Controls.Add(this.txt_PaidAmount);
            this.guna2Panel1.Controls.Add(this.txt_TotalAmount);
            this.guna2Panel1.Controls.Add(this.txt_RemainngAmount);
            this.guna2Panel1.Controls.Add(this.label8);
            this.guna2Panel1.Controls.Add(this.lbl_waletID);
            this.guna2Panel1.Controls.Add(this.lblpresentation);
            this.guna2Panel1.Location = new System.Drawing.Point(239, -4);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(949, 561);
            this.guna2Panel1.TabIndex = 0;
            // 
            // ddl_distributer
            // 
            this.ddl_distributer.Font = new System.Drawing.Font("Yu Gothic", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddl_distributer.FormattingEnabled = true;
            this.ddl_distributer.Location = new System.Drawing.Point(386, 177);
            this.ddl_distributer.Name = "ddl_distributer";
            this.ddl_distributer.Size = new System.Drawing.Size(306, 31);
            this.ddl_distributer.TabIndex = 44;
            this.ddl_distributer.TextChanged += new System.EventHandler(this.ddl_distributer_TextChanged);
            // 
            // ddl_customer
            // 
            this.ddl_customer.Font = new System.Drawing.Font("Yu Gothic", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddl_customer.FormattingEnabled = true;
            this.ddl_customer.Location = new System.Drawing.Point(385, 116);
            this.ddl_customer.Name = "ddl_customer";
            this.ddl_customer.Size = new System.Drawing.Size(307, 31);
            this.ddl_customer.TabIndex = 43;
            this.ddl_customer.TextChanged += new System.EventHandler(this.ddl_customer_TextChanged);
            // 
            // btnsubmit
            // 
            this.btnsubmit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnsubmit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnsubmit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnsubmit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnsubmit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.btnsubmit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnsubmit.ForeColor = System.Drawing.Color.White;
            this.btnsubmit.Location = new System.Drawing.Point(141, 492);
            this.btnsubmit.Name = "btnsubmit";
            this.btnsubmit.Size = new System.Drawing.Size(616, 40);
            this.btnsubmit.TabIndex = 42;
            this.btnsubmit.Text = "submit";
            this.btnsubmit.Click += new System.EventHandler(this.btnsubmit_Click);
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label7.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(219, 239);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(167, 37);
            this.label7.TabIndex = 41;
            this.label7.Text = "TotalAmount";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label9.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(219, 302);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(167, 37);
            this.label9.TabIndex = 41;
            this.label9.Text = "PaidAmount";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label6.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(219, 362);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(167, 37);
            this.label6.TabIndex = 41;
            this.label6.Text = "RemainingAmount";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label3.Font = new System.Drawing.Font("Gadugi", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(220, 177);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(167, 37);
            this.label3.TabIndex = 41;
            this.label3.Text = "distributer";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label4.Font = new System.Drawing.Font("Gadugi", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(219, 116);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 37);
            this.label4.TabIndex = 41;
            this.label4.Text = "Customer";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_PaidAmount
            // 
            this.txt_PaidAmount.BorderColor = System.Drawing.Color.Transparent;
            this.txt_PaidAmount.BorderRadius = 12;
            this.txt_PaidAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_PaidAmount.CustomizableEdges.BottomLeft = false;
            this.txt_PaidAmount.CustomizableEdges.TopLeft = false;
            this.txt_PaidAmount.CustomizableEdges.TopRight = false;
            this.txt_PaidAmount.DefaultText = "";
            this.txt_PaidAmount.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_PaidAmount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_PaidAmount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_PaidAmount.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_PaidAmount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_PaidAmount.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.txt_PaidAmount.ForeColor = System.Drawing.Color.Black;
            this.txt_PaidAmount.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_PaidAmount.Location = new System.Drawing.Point(385, 302);
            this.txt_PaidAmount.Margin = new System.Windows.Forms.Padding(4);
            this.txt_PaidAmount.Name = "txt_PaidAmount";
            this.txt_PaidAmount.PasswordChar = '\0';
            this.txt_PaidAmount.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(113)))));
            this.txt_PaidAmount.PlaceholderText = "Enter paidAmount";
            this.txt_PaidAmount.SelectedText = "";
            this.txt_PaidAmount.Size = new System.Drawing.Size(309, 37);
            this.txt_PaidAmount.TabIndex = 40;
            this.txt_PaidAmount.TextChanged += new System.EventHandler(this.txt_PaidAmount_TextChanged);
            // 
            // txt_TotalAmount
            // 
            this.txt_TotalAmount.BorderColor = System.Drawing.Color.Transparent;
            this.txt_TotalAmount.BorderRadius = 12;
            this.txt_TotalAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_TotalAmount.CustomizableEdges.BottomLeft = false;
            this.txt_TotalAmount.CustomizableEdges.TopLeft = false;
            this.txt_TotalAmount.CustomizableEdges.TopRight = false;
            this.txt_TotalAmount.DefaultText = "";
            this.txt_TotalAmount.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_TotalAmount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_TotalAmount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TotalAmount.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TotalAmount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TotalAmount.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.txt_TotalAmount.ForeColor = System.Drawing.Color.Black;
            this.txt_TotalAmount.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TotalAmount.Location = new System.Drawing.Point(385, 239);
            this.txt_TotalAmount.Margin = new System.Windows.Forms.Padding(4);
            this.txt_TotalAmount.Name = "txt_TotalAmount";
            this.txt_TotalAmount.PasswordChar = '\0';
            this.txt_TotalAmount.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(113)))));
            this.txt_TotalAmount.PlaceholderText = "Total Amount";
            this.txt_TotalAmount.ReadOnly = true;
            this.txt_TotalAmount.SelectedText = "";
            this.txt_TotalAmount.Size = new System.Drawing.Size(309, 37);
            this.txt_TotalAmount.TabIndex = 40;
            // 
            // txt_RemainngAmount
            // 
            this.txt_RemainngAmount.BorderColor = System.Drawing.Color.Transparent;
            this.txt_RemainngAmount.BorderRadius = 12;
            this.txt_RemainngAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RemainngAmount.CustomizableEdges.BottomLeft = false;
            this.txt_RemainngAmount.CustomizableEdges.TopLeft = false;
            this.txt_RemainngAmount.CustomizableEdges.TopRight = false;
            this.txt_RemainngAmount.DefaultText = "";
            this.txt_RemainngAmount.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_RemainngAmount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_RemainngAmount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_RemainngAmount.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_RemainngAmount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_RemainngAmount.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.txt_RemainngAmount.ForeColor = System.Drawing.Color.Black;
            this.txt_RemainngAmount.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_RemainngAmount.Location = new System.Drawing.Point(384, 362);
            this.txt_RemainngAmount.Margin = new System.Windows.Forms.Padding(4);
            this.txt_RemainngAmount.Name = "txt_RemainngAmount";
            this.txt_RemainngAmount.PasswordChar = '\0';
            this.txt_RemainngAmount.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(113)))));
            this.txt_RemainngAmount.PlaceholderText = "Enter RemainingAmount";
            this.txt_RemainngAmount.ReadOnly = true;
            this.txt_RemainngAmount.SelectedText = "";
            this.txt_RemainngAmount.Size = new System.Drawing.Size(309, 37);
            this.txt_RemainngAmount.TabIndex = 40;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(433, 150);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(54, 23);
            this.label8.TabIndex = 1;
            this.label8.Text = "OR";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_waletID
            // 
            this.lbl_waletID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_waletID.ForeColor = System.Drawing.Color.White;
            this.lbl_waletID.Location = new System.Drawing.Point(223, 82);
            this.lbl_waletID.Name = "lbl_waletID";
            this.lbl_waletID.Size = new System.Drawing.Size(36, 23);
            this.lbl_waletID.TabIndex = 1;
            this.lbl_waletID.Text = " ";
            this.lbl_waletID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblpresentation
            // 
            this.lblpresentation.BackColor = System.Drawing.Color.White;
            this.lblpresentation.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpresentation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(139)))));
            this.lblpresentation.Location = new System.Drawing.Point(120, 9);
            this.lblpresentation.Name = "lblpresentation";
            this.lblpresentation.Size = new System.Drawing.Size(658, 61);
            this.lblpresentation.TabIndex = 0;
            this.lblpresentation.Text = "walletEntry";
            this.lblpresentation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label2.Font = new System.Drawing.Font("Gadugi", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(219, 423);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(167, 37);
            this.label2.TabIndex = 41;
            this.label2.Text = "OrderStatus";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ddl_OrdeStatus
            // 
            this.ddl_OrdeStatus.Font = new System.Drawing.Font("Yu Gothic", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddl_OrdeStatus.FormattingEnabled = true;
            this.ddl_OrdeStatus.Items.AddRange(new object[] {
            "received",
            "pending"});
            this.ddl_OrdeStatus.Location = new System.Drawing.Point(385, 423);
            this.ddl_OrdeStatus.Name = "ddl_OrdeStatus";
            this.ddl_OrdeStatus.Size = new System.Drawing.Size(306, 31);
            this.ddl_OrdeStatus.TabIndex = 44;
            this.ddl_OrdeStatus.TextChanged += new System.EventHandler(this.ddl_distributer_TextChanged);
            // 
            // walletEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(32)))), ((int)(((byte)(60)))));
            this.Controls.Add(this.guna2Panel1);
            this.Name = "walletEntry";
            this.Size = new System.Drawing.Size(1306, 560);
            this.guna2Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label lbl_waletID;
        private System.Windows.Forms.Label lblpresentation;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2Button btnsubmit;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txt_PaidAmount;
        private Guna.UI2.WinForms.Guna2TextBox txt_TotalAmount;
        private Guna.UI2.WinForms.Guna2TextBox txt_RemainngAmount;
        private System.Windows.Forms.ComboBox ddl_distributer;
        private System.Windows.Forms.ComboBox ddl_customer;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox ddl_OrdeStatus;
        private System.Windows.Forms.Label label2;
    }
}
