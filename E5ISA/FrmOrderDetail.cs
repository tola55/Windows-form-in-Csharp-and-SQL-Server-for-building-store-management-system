using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E5ISA
{
    public partial class FrmOrderDetail : Form
    {  
        E5 d = new E5();
        DataTable dt;
        SqlDataAdapter dap;
        SqlCommand com;
        Decimal Total = 0;

        public FrmOrderDetail()
        {
            InitializeComponent();
        }

        private void FrmOrderDetail_Load(object sender, EventArgs e)
        {
            try
            {
                d.Connection();
                dap = new SqlDataAdapter("SELECT * FROM fnGetAllStaff()", d.conn);
                dt = new DataTable();
                dap.Fill(dt);

                cboStID.Items.Clear();
                cboStID.DataSource = null;

                cboStID.DataSource = dt;
                cboStID.DisplayMember = "StaffID";
                cboStID.ValueMember = "FullName";

                dap = new SqlDataAdapter("SELECT * FROM fnGetAllCus()", d.conn);
                dt = new DataTable();
                dap.Fill(dt);
                cboCusID.Items.Clear();
                cboCusID.DataSource = dt;

                cboCusID.DataSource = dt;
                cboCusID.DisplayMember = "cusID";
                cboCusID.ValueMember = "CusName";

                lsv.Clear();
                lsv.View = View.Details;
                lsv.Columns.Add("Product ID", 100);
                lsv.Columns.Add("Product Name", 200);
                lsv.Columns.Add("Quantity", 100);
                lsv.Columns.Add("Price", 150);
                lsv.Columns.Add("Amount", 120);
                Total = 0;
            }
            catch (Exception ex) {
                MessageBox.Show("Error: " + ex);
            }

        }

        private void cboSupID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtStaName.Text = cboStID.SelectedValue.ToString();
        }

        private void cboCusID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtCusName.Text = cboCusID.SelectedValue.ToString();
        }


        //private void txtProCode_Leave(object sender, EventArgs e)
        //{
        //    com = new SqlCommand("spGetProName", d.conn);
        //    com.CommandType = CommandType.StoredProcedure;
        //    com.Parameters.AddWithValue("@pc", txtProCode.Text);
        //    var dr = com.ExecuteReader();
        //    //txtProName.Text = dr.Read() ? dr.GetString(0) : null;
        //    if(dr.Read())
        //    {
        //        txtProName.Text = dr[0].ToString();
        //        txtProUP.Text = dr[1].ToString();
        //    }

        //    dr.Dispose();
        //}


        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Decimal amount, s;

                ListViewItem lv = null;

                foreach (ListViewItem item in lsv.Items)
                {
                    if (item.Text.Equals(txtProCode.Text, StringComparison.Ordinal))
                    {
                        lv = item;
                        break;
                    }
                }

                if (lv != null)
                {
                    //Console.WriteLine("txtProQty :);
                    var qty = 0;
                    qty = int.Parse(lv.SubItems[2].Text) + int.Parse(txtProQty.Text);
                    lv.SubItems[2].Text = qty.ToString();
                    Total = Total - decimal.Parse(lv.SubItems[4].Text, System.Globalization.NumberStyles.Currency);
                    var price = decimal.Parse(txtProUP.Text, NumberStyles.Currency);
                    amount = qty * price;
                    lv.SubItems[4].Text = string.Format("{0:c}", amount);
                    Total = amount + Total;
                }
                else
                {
                    ListViewItem item;
                    string[] arr = new string[5];
                    arr[0] = txtProCode.Text;
                    arr[1] = txtProName.Text;
                    arr[2] = txtProQty.Text;

                    s = decimal.Parse(txtProUP.Text);
                    arr[3] = string.Format("{0:c}", s);
                    amount = decimal.Parse(txtProQty.Text) * decimal.Parse(txtProUP.Text);
                    arr[4] = string.Format("{0:c}", amount);

                    item = new ListViewItem(arr);
                    lsv.Items.Add(item);
                    Total = Total + amount;

                }
                txtTotal.Text = string.Format("{0:c}", Total);
                txtProCode.Text = null;
                txtProName.Text = null;
                txtProQty.Text = null;
                txtProUP.Text = null;
            }catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            DialogResult re;
            foreach (ListViewItem item in lsv.Items)
            {
                if (item.Selected)
                {
                    re = MessageBox.Show("Do you want to remove this item?", "Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (re == DialogResult.Yes)
                    {
                        ListViewItem it = lsv.SelectedItems[0];
                        lsv.Items.Remove(item);
                        var a = Decimal.Parse(it.SubItems[4].Text, NumberStyles.Currency);
                        Total = Total - a;
                        txtTotal.Text = string.Format("{0:c}", Total);
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ///
            DataTable dtMaster = new DataTable();
            dtMaster.Columns.Add("ImpDate", typeof(string));
            dtMaster.Columns.Add("staffID", typeof(int));
            dtMaster.Columns.Add("FullName", typeof(string));
            dtMaster.Columns.Add("supID", typeof(string));
            dtMaster.Columns.Add("Supplier", typeof(string));
            dtMaster.Columns.Add("Total", typeof(string));
            /// Add to Database
            string impDate = this.impDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
            dtMaster.Rows.Add(DateTime.Parse(impDate.ToString()), cboStID.Text, txtStaName.Text, cboCusID.Text, txtCusName.Text, Total);

            /// IMPORT DETAIL
            DataTable dtDetail = new DataTable();
            dtDetail.Columns.Add("ProCode", typeof(string));
            dtDetail.Columns.Add("ProName", typeof(string));
            dtDetail.Columns.Add("Qty", typeof(int));
            dtDetail.Columns.Add("Price", typeof(float));
            dtDetail.Columns.Add("Amount", typeof(float));
            /// Add TO Database
            foreach (ListViewItem item in lsv.Items)
            {
                string pid = item.Text;
                string pn = item.SubItems[1].Text;
                int q = int.Parse(item.SubItems[2].Text);
                var p = decimal.Parse(item.SubItems[3].Text, NumberStyles.Currency);
                var a = decimal.Parse(item.SubItems[4].Text, NumberStyles.Currency);
                dtDetail.Rows.Add(pid, pn, q, p, a);
            }

            com = new SqlCommand("spSetOrderDetail", d.conn);
            com.CommandType = CommandType.StoredProcedure;

            /// Parameter for import master
            SqlParameter par1 = new SqlParameter();
            par1.ParameterName = "@OM";
            par1.SqlDbType = SqlDbType.Structured;
            par1.Value = dtMaster;
            com.Parameters.Add(par1);

            /// Paramenter for import detail
            SqlParameter par2 = new SqlParameter();
            par2.ParameterName = "@OD";
            par2.SqlDbType = SqlDbType.Structured;
            par2.Value = dtDetail;
            com.Parameters.Add(par2);

            com.ExecuteNonQuery();
            MessageBox.Show("New order detail added.");
        }

        private void lsv_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtProCode_TextChanged(object sender, EventArgs e)
        {
            com = new SqlCommand("spGetProName", d.conn);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@pc", txtProCode.Text);
            var dr = com.ExecuteReader();
            //txtProName.Text = dr.Read() ? dr.GetString(0) : null;
            if (dr.Read())
            {
                txtProName.Text = dr[0].ToString();
                txtProUP.Text = dr[1].ToString();
            }

            dr.Dispose();
        }
    }
}
