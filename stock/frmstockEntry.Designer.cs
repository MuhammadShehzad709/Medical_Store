namespace Medical_Store_.stock
{
    partial class frmstockEntry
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
            this.panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.ddl_packtype = new System.Windows.Forms.ComboBox();
            this.ddl_productdetail = new System.Windows.Forms.ComboBox();
            this.lblpresentation = new System.Windows.Forms.Label();
            this.lblstock = new System.Windows.Forms.Label();
            this.Btnsubmit = new Guna.UI2.WinForms.Guna2Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_extrapercentage = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_Stock = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_Batch_No = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_medicineName = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_TpPrice = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_reatailPrice = new Guna.UI2.WinForms.Guna2TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.ddl_packtype);
            this.panel1.Controls.Add(this.ddl_productdetail);
            this.panel1.Controls.Add(this.lblpresentation);
            this.panel1.Controls.Add(this.lblstock);
            this.panel1.Controls.Add(this.Btnsubmit);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txt_extrapercentage);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txt_Stock);
            this.panel1.Controls.Add(this.txt_Batch_No);
            this.panel1.Controls.Add(this.txt_medicineName);
            this.panel1.Controls.Add(this.txt_TpPrice);
            this.panel1.Controls.Add(this.txt_reatailPrice);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(103, -4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1166, 559);
            this.panel1.TabIndex = 0;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.dateTimePicker1.Location = new System.Drawing.Point(328, 387);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(384, 32);
            this.dateTimePicker1.TabIndex = 91;
            // 
            // ddl_packtype
            // 
            this.ddl_packtype.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.ddl_packtype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(139)))));
            this.ddl_packtype.FormattingEnabled = true;
            this.ddl_packtype.Items.AddRange(new object[] {
            "0",
            "1"});
            this.ddl_packtype.Location = new System.Drawing.Point(698, 309);
            this.ddl_packtype.Name = "ddl_packtype";
            this.ddl_packtype.Size = new System.Drawing.Size(239, 27);
            this.ddl_packtype.TabIndex = 44;
            this.ddl_packtype.TextChanged += new System.EventHandler(this.ddl_productdetail_TextChanged);
            // 
            // ddl_productdetail
            // 
            this.ddl_productdetail.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.ddl_productdetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(139)))));
            this.ddl_productdetail.FormattingEnabled = true;
            this.ddl_productdetail.Location = new System.Drawing.Point(331, 88);
            this.ddl_productdetail.Name = "ddl_productdetail";
            this.ddl_productdetail.Size = new System.Drawing.Size(238, 27);
            this.ddl_productdetail.TabIndex = 44;
            this.ddl_productdetail.TextChanged += new System.EventHandler(this.ddl_productdetail_TextChanged);
            // 
            // lblpresentation
            // 
            this.lblpresentation.BackColor = System.Drawing.Color.White;
            this.lblpresentation.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpresentation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(139)))));
            this.lblpresentation.Location = new System.Drawing.Point(233, 5);
            this.lblpresentation.Name = "lblpresentation";
            this.lblpresentation.Size = new System.Drawing.Size(705, 49);
            this.lblpresentation.TabIndex = 43;
            this.lblpresentation.Text = "insertData";
            this.lblpresentation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblstock
            // 
            this.lblstock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstock.ForeColor = System.Drawing.Color.White;
            this.lblstock.Location = new System.Drawing.Point(231, 58);
            this.lblstock.Name = "lblstock";
            this.lblstock.Size = new System.Drawing.Size(45, 24);
            this.lblstock.TabIndex = 42;
            this.lblstock.Text = " ";
            this.lblstock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Btnsubmit
            // 
            this.Btnsubmit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Btnsubmit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Btnsubmit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Btnsubmit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Btnsubmit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.Btnsubmit.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnsubmit.ForeColor = System.Drawing.Color.White;
            this.Btnsubmit.Location = new System.Drawing.Point(234, 455);
            this.Btnsubmit.Name = "Btnsubmit";
            this.Btnsubmit.Size = new System.Drawing.Size(703, 45);
            this.Btnsubmit.TabIndex = 41;
            this.Btnsubmit.Text = "submit";
            this.Btnsubmit.Click += new System.EventHandler(this.Btnsubmit_Click);
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label9.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(234, 309);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(94, 37);
            this.label9.TabIndex = 39;
            this.label9.Text = "Ex_per";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label7.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(232, 387);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(96, 37);
            this.label7.TabIndex = 39;
            this.label7.Text = "Exp_Date";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label6.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(237, 236);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 37);
            this.label6.TabIndex = 39;
            this.label6.Text = "stock";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label5.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(606, 236);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 37);
            this.label5.TabIndex = 39;
            this.label5.Text = "Batch";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label3.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(606, 161);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 37);
            this.label3.TabIndex = 39;
            this.label3.Text = "Tp_price";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label2.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(237, 161);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 37);
            this.label2.TabIndex = 39;
            this.label2.Text = "Rt_Price";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_extrapercentage
            // 
            this.txt_extrapercentage.BorderColor = System.Drawing.Color.Transparent;
            this.txt_extrapercentage.BorderRadius = 12;
            this.txt_extrapercentage.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_extrapercentage.CustomizableEdges.BottomLeft = false;
            this.txt_extrapercentage.CustomizableEdges.TopLeft = false;
            this.txt_extrapercentage.CustomizableEdges.TopRight = false;
            this.txt_extrapercentage.DefaultText = "";
            this.txt_extrapercentage.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_extrapercentage.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_extrapercentage.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_extrapercentage.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_extrapercentage.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_extrapercentage.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.txt_extrapercentage.ForeColor = System.Drawing.Color.Black;
            this.txt_extrapercentage.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_extrapercentage.Location = new System.Drawing.Point(327, 309);
            this.txt_extrapercentage.Margin = new System.Windows.Forms.Padding(4);
            this.txt_extrapercentage.Name = "txt_extrapercentage";
            this.txt_extrapercentage.PasswordChar = '\0';
            this.txt_extrapercentage.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(113)))));
            this.txt_extrapercentage.PlaceholderText = "Enter ExtraPercentage";
            this.txt_extrapercentage.SelectedText = "";
            this.txt_extrapercentage.Size = new System.Drawing.Size(244, 37);
            this.txt_extrapercentage.TabIndex = 38;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label1.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(606, 88);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 37);
            this.label1.TabIndex = 39;
            this.label1.Text = "Medicine";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Stock
            // 
            this.txt_Stock.BorderColor = System.Drawing.Color.Transparent;
            this.txt_Stock.BorderRadius = 12;
            this.txt_Stock.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Stock.CustomizableEdges.BottomLeft = false;
            this.txt_Stock.CustomizableEdges.TopLeft = false;
            this.txt_Stock.CustomizableEdges.TopRight = false;
            this.txt_Stock.DefaultText = "";
            this.txt_Stock.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_Stock.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_Stock.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Stock.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Stock.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Stock.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.txt_Stock.ForeColor = System.Drawing.Color.Black;
            this.txt_Stock.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Stock.Location = new System.Drawing.Point(329, 236);
            this.txt_Stock.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Stock.Name = "txt_Stock";
            this.txt_Stock.PasswordChar = '\0';
            this.txt_Stock.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(113)))));
            this.txt_Stock.PlaceholderText = "Enter Stock";
            this.txt_Stock.SelectedText = "";
            this.txt_Stock.Size = new System.Drawing.Size(242, 37);
            this.txt_Stock.TabIndex = 38;
            // 
            // txt_Batch_No
            // 
            this.txt_Batch_No.BorderColor = System.Drawing.Color.Transparent;
            this.txt_Batch_No.BorderRadius = 12;
            this.txt_Batch_No.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Batch_No.CustomizableEdges.BottomLeft = false;
            this.txt_Batch_No.CustomizableEdges.TopLeft = false;
            this.txt_Batch_No.CustomizableEdges.TopRight = false;
            this.txt_Batch_No.DefaultText = "";
            this.txt_Batch_No.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_Batch_No.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_Batch_No.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Batch_No.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Batch_No.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Batch_No.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.txt_Batch_No.ForeColor = System.Drawing.Color.Black;
            this.txt_Batch_No.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Batch_No.Location = new System.Drawing.Point(695, 236);
            this.txt_Batch_No.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Batch_No.Name = "txt_Batch_No";
            this.txt_Batch_No.PasswordChar = '\0';
            this.txt_Batch_No.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(113)))));
            this.txt_Batch_No.PlaceholderText = "Enter Batch_No";
            this.txt_Batch_No.SelectedText = "";
            this.txt_Batch_No.Size = new System.Drawing.Size(242, 37);
            this.txt_Batch_No.TabIndex = 38;
            // 
            // txt_medicineName
            // 
            this.txt_medicineName.BorderColor = System.Drawing.Color.Transparent;
            this.txt_medicineName.BorderRadius = 12;
            this.txt_medicineName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_medicineName.CustomizableEdges.BottomLeft = false;
            this.txt_medicineName.CustomizableEdges.TopLeft = false;
            this.txt_medicineName.CustomizableEdges.TopRight = false;
            this.txt_medicineName.DefaultText = "";
            this.txt_medicineName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_medicineName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_medicineName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_medicineName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_medicineName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_medicineName.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.txt_medicineName.ForeColor = System.Drawing.Color.Black;
            this.txt_medicineName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_medicineName.Location = new System.Drawing.Point(697, 88);
            this.txt_medicineName.Margin = new System.Windows.Forms.Padding(4);
            this.txt_medicineName.Name = "txt_medicineName";
            this.txt_medicineName.PasswordChar = '\0';
            this.txt_medicineName.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(113)))));
            this.txt_medicineName.PlaceholderText = "Enter Medicine";
            this.txt_medicineName.SelectedText = "";
            this.txt_medicineName.Size = new System.Drawing.Size(242, 37);
            this.txt_medicineName.TabIndex = 38;
            // 
            // txt_TpPrice
            // 
            this.txt_TpPrice.BorderColor = System.Drawing.Color.Transparent;
            this.txt_TpPrice.BorderRadius = 12;
            this.txt_TpPrice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_TpPrice.CustomizableEdges.BottomLeft = false;
            this.txt_TpPrice.CustomizableEdges.TopLeft = false;
            this.txt_TpPrice.CustomizableEdges.TopRight = false;
            this.txt_TpPrice.DefaultText = "";
            this.txt_TpPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_TpPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_TpPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TpPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TpPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TpPrice.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.txt_TpPrice.ForeColor = System.Drawing.Color.Black;
            this.txt_TpPrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TpPrice.Location = new System.Drawing.Point(695, 161);
            this.txt_TpPrice.Margin = new System.Windows.Forms.Padding(4);
            this.txt_TpPrice.Name = "txt_TpPrice";
            this.txt_TpPrice.PasswordChar = '\0';
            this.txt_TpPrice.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(113)))));
            this.txt_TpPrice.PlaceholderText = "Enter TotalPrice";
            this.txt_TpPrice.SelectedText = "";
            this.txt_TpPrice.Size = new System.Drawing.Size(242, 37);
            this.txt_TpPrice.TabIndex = 38;
            // 
            // txt_reatailPrice
            // 
            this.txt_reatailPrice.BorderColor = System.Drawing.Color.Transparent;
            this.txt_reatailPrice.BorderRadius = 12;
            this.txt_reatailPrice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_reatailPrice.CustomizableEdges.BottomLeft = false;
            this.txt_reatailPrice.CustomizableEdges.TopLeft = false;
            this.txt_reatailPrice.CustomizableEdges.TopRight = false;
            this.txt_reatailPrice.DefaultText = "";
            this.txt_reatailPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_reatailPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_reatailPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_reatailPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_reatailPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_reatailPrice.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.txt_reatailPrice.ForeColor = System.Drawing.Color.Black;
            this.txt_reatailPrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_reatailPrice.Location = new System.Drawing.Point(329, 161);
            this.txt_reatailPrice.Margin = new System.Windows.Forms.Padding(4);
            this.txt_reatailPrice.Name = "txt_reatailPrice";
            this.txt_reatailPrice.PasswordChar = '\0';
            this.txt_reatailPrice.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(113)))));
            this.txt_reatailPrice.PlaceholderText = "Enter RetailPrice";
            this.txt_reatailPrice.SelectedText = "";
            this.txt_reatailPrice.Size = new System.Drawing.Size(242, 37);
            this.txt_reatailPrice.TabIndex = 38;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label8.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(606, 309);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 37);
            this.label8.TabIndex = 39;
            this.label8.Text = "Pack";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label4.Font = new System.Drawing.Font("Gadugi", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(237, 88);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 37);
            this.label4.TabIndex = 39;
            this.label4.Text = "MedDetail";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmstockEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(32)))), ((int)(((byte)(60)))));
            this.Controls.Add(this.panel1);
            this.Name = "frmstockEntry";
            this.Size = new System.Drawing.Size(1289, 609);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox txt_extrapercentage;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txt_Stock;
        private Guna.UI2.WinForms.Guna2TextBox txt_Batch_No;
        private Guna.UI2.WinForms.Guna2TextBox txt_TpPrice;
        private Guna.UI2.WinForms.Guna2TextBox txt_reatailPrice;
        private System.Windows.Forms.Label lblstock;
        private Guna.UI2.WinForms.Guna2Button Btnsubmit;
        private System.Windows.Forms.Label lblpresentation;
        private System.Windows.Forms.ComboBox ddl_productdetail;
        private Guna.UI2.WinForms.Guna2TextBox txt_medicineName;
        private System.Windows.Forms.ComboBox ddl_packtype;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
    }
}
