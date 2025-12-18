namespace E5ISA
{
    partial class FrmImportDetail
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtProName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtProCode = new System.Windows.Forms.TextBox();
            this.txtProUP = new System.Windows.Forms.TextBox();
            this.txtProQty = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtStName = new System.Windows.Forms.TextBox();
            this.txtSupID = new System.Windows.Forms.TextBox();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.impDate = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.cboStID = new System.Windows.Forms.ComboBox();
            this.cboSupName = new System.Windows.Forms.ComboBox();
            this.lsv = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(321, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "Import Detail";
            // 
            // txtProName
            // 
            this.txtProName.Location = new System.Drawing.Point(151, 68);
            this.txtProName.Name = "txtProName";
            this.txtProName.Size = new System.Drawing.Size(214, 37);
            this.txtProName.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F);
            this.label2.Location = new System.Drawing.Point(12, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "Product\'s Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F);
            this.label4.Location = new System.Drawing.Point(12, 116);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 29);
            this.label4.TabIndex = 6;
            this.label4.Text = "Product\'s Code";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F);
            this.label5.Location = new System.Drawing.Point(12, 157);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 29);
            this.label5.TabIndex = 7;
            this.label5.Text = "Quantity";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F);
            this.label6.Location = new System.Drawing.Point(12, 198);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 29);
            this.label6.TabIndex = 8;
            this.label6.Text = "Unit Price";
            // 
            // txtProCode
            // 
            this.txtProCode.Enabled = false;
            this.txtProCode.Location = new System.Drawing.Point(151, 109);
            this.txtProCode.Name = "txtProCode";
            this.txtProCode.Size = new System.Drawing.Size(214, 37);
            this.txtProCode.TabIndex = 9;
            this.txtProCode.Text = "Auto-ID";
            this.txtProCode.Leave += new System.EventHandler(this.txtProCode_Leave);
            // 
            // txtProUP
            // 
            this.txtProUP.Location = new System.Drawing.Point(151, 193);
            this.txtProUP.Name = "txtProUP";
            this.txtProUP.Size = new System.Drawing.Size(214, 37);
            this.txtProUP.TabIndex = 10;
            // 
            // txtProQty
            // 
            this.txtProQty.Location = new System.Drawing.Point(151, 152);
            this.txtProQty.Name = "txtProQty";
            this.txtProQty.Size = new System.Drawing.Size(214, 37);
            this.txtProQty.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F);
            this.label7.Location = new System.Drawing.Point(414, 75);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 29);
            this.label7.TabIndex = 12;
            this.label7.Text = "Staff\'s ID";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F);
            this.label8.Location = new System.Drawing.Point(414, 116);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(101, 29);
            this.label8.TabIndex = 13;
            this.label8.Text = "Staff\'s Name";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F);
            this.label9.Location = new System.Drawing.Point(414, 157);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(100, 29);
            this.label9.TabIndex = 14;
            this.label9.Text = "Supplier\'s ID";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F);
            this.label10.Location = new System.Drawing.Point(414, 198);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(136, 29);
            this.label10.TabIndex = 15;
            this.label10.Text = "Suppplier\'s Name";
            // 
            // txtStName
            // 
            this.txtStName.Enabled = false;
            this.txtStName.Location = new System.Drawing.Point(568, 108);
            this.txtStName.Name = "txtStName";
            this.txtStName.Size = new System.Drawing.Size(200, 37);
            this.txtStName.TabIndex = 16;
            // 
            // txtSupID
            // 
            this.txtSupID.Enabled = false;
            this.txtSupID.Location = new System.Drawing.Point(568, 148);
            this.txtSupID.Name = "txtSupID";
            this.txtSupID.Size = new System.Drawing.Size(200, 37);
            this.txtSupID.TabIndex = 18;
            // 
            // btnRemove
            // 
            this.btnRemove.Font = new System.Drawing.Font("Khmer OS Siemreap", 10F);
            this.btnRemove.Location = new System.Drawing.Point(680, 367);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(88, 37);
            this.btnRemove.TabIndex = 24;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Khmer OS Siemreap", 10F);
            this.btnAdd.Location = new System.Drawing.Point(680, 324);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(88, 37);
            this.btnAdd.TabIndex = 25;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Khmer OS Siemreap", 10F);
            this.btnSave.Location = new System.Drawing.Point(680, 593);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 37);
            this.btnSave.TabIndex = 26;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F);
            this.label3.Location = new System.Drawing.Point(413, 601);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 29);
            this.label3.TabIndex = 27;
            this.label3.Text = "Total";
            // 
            // txtTotal
            // 
            this.txtTotal.Enabled = false;
            this.txtTotal.Location = new System.Drawing.Point(478, 593);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(158, 37);
            this.txtTotal.TabIndex = 28;
            //this.txtTotal.TextChanged += new System.EventHandler(this.txtTotal_TextChanged);
            // 
            // impDate
            // 
            this.impDate.CalendarFont = new System.Drawing.Font("Khmer Pen Eng", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.impDate.Font = new System.Drawing.Font("Khmer OS Siemreap", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.impDate.Location = new System.Drawing.Point(568, 236);
            this.impDate.Name = "impDate";
            this.impDate.Size = new System.Drawing.Size(200, 28);
            this.impDate.TabIndex = 29;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F);
            this.label11.Location = new System.Drawing.Point(414, 236);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(94, 29);
            this.label11.TabIndex = 30;
            this.label11.Text = "Import Date";
            // 
            // cboStID
            // 
            this.cboStID.FormattingEnabled = true;
            this.cboStID.Location = new System.Drawing.Point(568, 68);
            this.cboStID.Name = "cboStID";
            this.cboStID.Size = new System.Drawing.Size(200, 37);
            this.cboStID.TabIndex = 31;
            this.cboStID.SelectionChangeCommitted += new System.EventHandler(this.cboStID_SelectionChangeCommitted);
            // 
            // cboSupName
            // 
            this.cboSupName.FormattingEnabled = true;
            this.cboSupName.Location = new System.Drawing.Point(568, 189);
            this.cboSupName.Name = "cboSupName";
            this.cboSupName.Size = new System.Drawing.Size(200, 37);
            this.cboSupName.TabIndex = 32;
            this.cboSupName.SelectionChangeCommitted += new System.EventHandler(this.cboSupName_SelectionChangeCommitted);
            // 
            // lsv
            // 
            this.lsv.FullRowSelect = true;
            this.lsv.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lsv.HideSelection = false;
            this.lsv.Location = new System.Drawing.Point(16, 324);
            this.lsv.MultiSelect = false;
            this.lsv.Name = "lsv";
            this.lsv.Size = new System.Drawing.Size(658, 263);
            this.lsv.TabIndex = 33;
            this.lsv.UseCompatibleStateImageBehavior = false;
            // 
            // FrmImportDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(797, 639);
            this.Controls.Add(this.lsv);
            this.Controls.Add(this.cboSupName);
            this.Controls.Add(this.cboStID);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.impDate);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.txtSupID);
            this.Controls.Add(this.txtStName);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtProQty);
            this.Controls.Add(this.txtProUP);
            this.Controls.Add(this.txtProCode);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtProName);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.Name = "FrmImportDetail";
            this.Text = "Form Import Detail";
            this.Load += new System.EventHandler(this.FrmImportDetail_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtProName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtProCode;
        private System.Windows.Forms.TextBox txtProUP;
        private System.Windows.Forms.TextBox txtProQty;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtStName;
        private System.Windows.Forms.TextBox txtSupID;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.DateTimePicker impDate;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cboStID;
        private System.Windows.Forms.ComboBox cboSupName;
        private System.Windows.Forms.ListView lsv;
    }
}