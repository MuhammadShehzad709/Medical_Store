namespace Medical_Store_
{
    partial class frm_Expense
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
            this.txt_ExpenseDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.ddl_Status = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btn_Submit = new Guna.UI2.WinForms.Guna2Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.ExpenseHead = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_Expense = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.txt_ExpenseDate);
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.Controls.Add(this.ddl_Status);
            this.guna2Panel1.Controls.Add(this.btn_Submit);
            this.guna2Panel1.Controls.Add(this.label4);
            this.guna2Panel1.Controls.Add(this.label2);
            this.guna2Panel1.Controls.Add(this.label3);
            this.guna2Panel1.Controls.Add(this.ExpenseHead);
            this.guna2Panel1.Controls.Add(this.txt_Expense);
            this.guna2Panel1.Location = new System.Drawing.Point(212, 49);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(682, 398);
            this.guna2Panel1.TabIndex = 0;
            // 
            // txt_ExpenseDate
            // 
            this.txt_ExpenseDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ExpenseDate.Location = new System.Drawing.Point(278, 192);
            this.txt_ExpenseDate.Name = "txt_ExpenseDate";
            this.txt_ExpenseDate.Size = new System.Drawing.Size(267, 30);
            this.txt_ExpenseDate.TabIndex = 67;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label1.Font = new System.Drawing.Font("Gadugi", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(138, 192);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 37);
            this.label1.TabIndex = 66;
            this.label1.Text = "Expense Date";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ddl_Status
            // 
            this.ddl_Status.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(32)))), ((int)(((byte)(60)))));
            this.ddl_Status.BorderColor = System.Drawing.Color.White;
            this.ddl_Status.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.ddl_Status.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddl_Status.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ddl_Status.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ddl_Status.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddl_Status.ForeColor = System.Drawing.Color.Black;
            this.ddl_Status.ItemHeight = 30;
            this.ddl_Status.Items.AddRange(new object[] {
            "Active",
            "NonActive"});
            this.ddl_Status.Location = new System.Drawing.Point(278, 116);
            this.ddl_Status.Name = "ddl_Status";
            this.ddl_Status.Size = new System.Drawing.Size(269, 36);
            this.ddl_Status.TabIndex = 64;
            // 
            // btn_Submit
            // 
            this.btn_Submit.BorderThickness = 1;
            this.btn_Submit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Submit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Submit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Submit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Submit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.btn_Submit.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Submit.ForeColor = System.Drawing.Color.White;
            this.btn_Submit.Location = new System.Drawing.Point(95, 322);
            this.btn_Submit.Name = "btn_Submit";
            this.btn_Submit.Size = new System.Drawing.Size(493, 43);
            this.btn_Submit.TabIndex = 63;
            this.btn_Submit.Text = "Submit";
            this.btn_Submit.Click += new System.EventHandler(this.btn_Submit_Click);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label4.Font = new System.Drawing.Font("Gadugi", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(138, 259);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 37);
            this.label4.TabIndex = 56;
            this.label4.Text = "ExpenseHead";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label2.Font = new System.Drawing.Font("Gadugi", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(138, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 46);
            this.label2.TabIndex = 57;
            this.label2.Text = "status";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(88)))), ((int)(((byte)(29)))));
            this.label3.Font = new System.Drawing.Font("Gadugi", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(138, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 37);
            this.label3.TabIndex = 59;
            this.label3.Text = "Expense";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ExpenseHead
            // 
            this.ExpenseHead.BorderColor = System.Drawing.Color.Transparent;
            this.ExpenseHead.BorderRadius = 12;
            this.ExpenseHead.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ExpenseHead.CustomizableEdges.BottomLeft = false;
            this.ExpenseHead.CustomizableEdges.TopLeft = false;
            this.ExpenseHead.CustomizableEdges.TopRight = false;
            this.ExpenseHead.DefaultText = " ";
            this.ExpenseHead.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.ExpenseHead.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.ExpenseHead.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.ExpenseHead.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.ExpenseHead.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ExpenseHead.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.ExpenseHead.ForeColor = System.Drawing.Color.Black;
            this.ExpenseHead.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ExpenseHead.Location = new System.Drawing.Point(276, 258);
            this.ExpenseHead.Margin = new System.Windows.Forms.Padding(4);
            this.ExpenseHead.Name = "ExpenseHead";
            this.ExpenseHead.PasswordChar = '\0';
            this.ExpenseHead.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(113)))));
            this.ExpenseHead.PlaceholderText = "";
            this.ExpenseHead.SelectedText = "";
            this.ExpenseHead.Size = new System.Drawing.Size(269, 37);
            this.ExpenseHead.TabIndex = 62;
            // 
            // txt_Expense
            // 
            this.txt_Expense.BorderColor = System.Drawing.Color.Transparent;
            this.txt_Expense.BorderRadius = 12;
            this.txt_Expense.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Expense.CustomizableEdges.BottomLeft = false;
            this.txt_Expense.CustomizableEdges.TopLeft = false;
            this.txt_Expense.CustomizableEdges.TopRight = false;
            this.txt_Expense.DefaultText = " ";
            this.txt_Expense.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_Expense.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_Expense.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Expense.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Expense.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Expense.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.txt_Expense.ForeColor = System.Drawing.Color.Black;
            this.txt_Expense.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Expense.Location = new System.Drawing.Point(275, 34);
            this.txt_Expense.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Expense.Name = "txt_Expense";
            this.txt_Expense.PasswordChar = '\0';
            this.txt_Expense.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(41)))), ((int)(((byte)(113)))));
            this.txt_Expense.PlaceholderText = "";
            this.txt_Expense.SelectedText = "";
            this.txt_Expense.Size = new System.Drawing.Size(269, 37);
            this.txt_Expense.TabIndex = 60;
            // 
            // frm_Expense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(32)))), ((int)(((byte)(60)))));
            this.Controls.Add(this.guna2Panel1);
            this.Name = "frm_Expense";
            this.Size = new System.Drawing.Size(1262, 557);
            this.guna2Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2ComboBox ddl_Status;
        private Guna.UI2.WinForms.Guna2Button btn_Submit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox ExpenseHead;
        private Guna.UI2.WinForms.Guna2TextBox txt_Expense;
        private System.Windows.Forms.DateTimePicker txt_ExpenseDate;
        private System.Windows.Forms.Label label1;
    }
}
