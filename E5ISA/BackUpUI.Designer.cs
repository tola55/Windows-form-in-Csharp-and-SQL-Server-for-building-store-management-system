namespace E5ISA
{
    partial class BackUpUI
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label4 = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.panel14 = new System.Windows.Forms.Panel();
            this.lbTotalPaym = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label19 = new System.Windows.Forms.Label();
            this.panel13 = new System.Windows.Forms.Panel();
            this.lbTotalProd = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.panel12 = new System.Windows.Forms.Panel();
            this.lbTotalCust = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.panel11 = new System.Windows.Forms.Panel();
            this.lbTotalOrd = new System.Windows.Forms.Label();
            this.lable4 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.lbTotalInc = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.panel14.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.panel13.SuspendLayout();
            this.panel12.SuspendLayout();
            this.panel11.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(522, 209);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(173, 36);
            this.label4.TabIndex = 29;
            this.label4.Text = "Monthly Income";
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(13, 258);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersWidth = 51;
            this.dgv.Size = new System.Drawing.Size(494, 375);
            this.dgv.TabIndex = 28;
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            // 
            // panel14
            // 
            this.panel14.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panel14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel14.Controls.Add(this.lbTotalPaym);
            this.panel14.Controls.Add(this.label5);
            this.panel14.Location = new System.Drawing.Point(1047, 77);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(237, 104);
            this.panel14.TabIndex = 27;
            // 
            // lbTotalPaym
            // 
            this.lbTotalPaym.AutoSize = true;
            this.lbTotalPaym.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalPaym.ForeColor = System.Drawing.Color.White;
            this.lbTotalPaym.Location = new System.Drawing.Point(12, 57);
            this.lbTotalPaym.Name = "lbTotalPaym";
            this.lbTotalPaym.Size = new System.Drawing.Size(27, 36);
            this.lbTotalPaym.TabIndex = 5;
            this.lbTotalPaym.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(156, 36);
            this.label5.TabIndex = 4;
            this.label5.Text = "Total Payment";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(925, 21);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 35);
            this.btnRefresh.TabIndex = 26;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // chart1
            // 
            this.chart1.BackColor = System.Drawing.Color.Silver;
            this.chart1.BorderlineColor = System.Drawing.Color.Gainsboro;
            chartArea1.AxisX.Interval = 1D;
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            this.chart1.Cursor = System.Windows.Forms.Cursors.Default;
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(530, 258);
            this.chart1.Name = "chart1";
            this.chart1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Bright;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Month";
            series1.YValuesPerPoint = 2;
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(754, 375);
            this.chart1.TabIndex = 25;
            this.chart1.Text = "chart1";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.White;
            this.label19.Location = new System.Drawing.Point(7, 209);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(189, 36);
            this.label19.TabIndex = 24;
            this.label19.Text = "Highest Purchase";
            // 
            // panel13
            // 
            this.panel13.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panel13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel13.Controls.Add(this.lbTotalProd);
            this.panel13.Controls.Add(this.label18);
            this.panel13.Location = new System.Drawing.Point(788, 77);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(237, 104);
            this.panel13.TabIndex = 23;
            // 
            // lbTotalProd
            // 
            this.lbTotalProd.AutoSize = true;
            this.lbTotalProd.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalProd.ForeColor = System.Drawing.Color.White;
            this.lbTotalProd.Location = new System.Drawing.Point(12, 57);
            this.lbTotalProd.Name = "lbTotalProd";
            this.lbTotalProd.Size = new System.Drawing.Size(27, 36);
            this.lbTotalProd.TabIndex = 5;
            this.lbTotalProd.Text = "0";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(12, 10);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(132, 36);
            this.label18.TabIndex = 4;
            this.label18.Text = "All Products";
            // 
            // panel12
            // 
            this.panel12.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel12.Controls.Add(this.lbTotalCust);
            this.panel12.Controls.Add(this.label20);
            this.panel12.Location = new System.Drawing.Point(530, 77);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(237, 104);
            this.panel12.TabIndex = 22;
            // 
            // lbTotalCust
            // 
            this.lbTotalCust.AutoSize = true;
            this.lbTotalCust.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalCust.ForeColor = System.Drawing.Color.White;
            this.lbTotalCust.Location = new System.Drawing.Point(12, 57);
            this.lbTotalCust.Name = "lbTotalCust";
            this.lbTotalCust.Size = new System.Drawing.Size(27, 36);
            this.lbTotalCust.TabIndex = 5;
            this.lbTotalCust.Text = "0";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(12, 10);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(157, 36);
            this.label20.TabIndex = 4;
            this.label20.Text = "All Customers ";
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel11.Controls.Add(this.lbTotalOrd);
            this.panel11.Controls.Add(this.lable4);
            this.panel11.Location = new System.Drawing.Point(270, 77);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(237, 104);
            this.panel11.TabIndex = 21;
            // 
            // lbTotalOrd
            // 
            this.lbTotalOrd.AutoSize = true;
            this.lbTotalOrd.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalOrd.ForeColor = System.Drawing.Color.White;
            this.lbTotalOrd.Location = new System.Drawing.Point(12, 57);
            this.lbTotalOrd.Name = "lbTotalOrd";
            this.lbTotalOrd.Size = new System.Drawing.Size(27, 36);
            this.lbTotalOrd.TabIndex = 5;
            this.lbTotalOrd.Text = "0";
            // 
            // lable4
            // 
            this.lable4.AutoSize = true;
            this.lable4.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lable4.Location = new System.Drawing.Point(12, 10);
            this.lable4.Name = "lable4";
            this.lable4.Size = new System.Drawing.Size(148, 36);
            this.lable4.TabIndex = 4;
            this.lable4.Text = "Total Ordered";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(16, 21);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(101, 36);
            this.label12.TabIndex = 20;
            this.label12.Text = "Overview";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.lbTotalInc);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(12, 77);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(237, 104);
            this.panel3.TabIndex = 19;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(12, 57);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(27, 36);
            this.label6.TabIndex = 6;
            this.label6.Text = "$";
            // 
            // lbTotalInc
            // 
            this.lbTotalInc.AutoSize = true;
            this.lbTotalInc.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalInc.ForeColor = System.Drawing.Color.White;
            this.lbTotalInc.Location = new System.Drawing.Point(34, 57);
            this.lbTotalInc.Name = "lbTotalInc";
            this.lbTotalInc.Size = new System.Drawing.Size(58, 36);
            this.lbTotalInc.TabIndex = 5;
            this.lbTotalInc.Text = "0.00";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Khmer OS Siemreap", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 36);
            this.label3.TabIndex = 4;
            this.label3.Text = "Total Incomes";
            // 
            // BackUpUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1540, 845);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.panel14);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.panel13);
            this.Controls.Add(this.panel12);
            this.Controls.Add(this.panel11);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.panel3);
            this.Font = new System.Drawing.Font("Khmer OS Siemreap", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "BackUpUI";
            this.Text = "BackUpUI";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.panel14.ResumeLayout(false);
            this.panel14.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.panel13.ResumeLayout(false);
            this.panel13.PerformLayout();
            this.panel12.ResumeLayout(false);
            this.panel12.PerformLayout();
            this.panel11.ResumeLayout(false);
            this.panel11.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Panel panel14;
        private System.Windows.Forms.Label lbTotalPaym;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Label lbTotalProd;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.Label lbTotalCust;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Label lbTotalOrd;
        private System.Windows.Forms.Label lable4;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbTotalInc;
        private System.Windows.Forms.Label label3;
    }
}