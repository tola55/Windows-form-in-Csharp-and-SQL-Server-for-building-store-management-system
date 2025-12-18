using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E5ISA
{
    public partial class frmPayments : Form
    {
        E5 d = new E5();
        DataTable dt;
        SqlDataAdapter dap;
        SqlCommand com;
        Decimal Total = 0;

        public frmPayments()
        {
            InitializeComponent();
        }

        private void frmPayments_Load(object sender, EventArgs e)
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
                cboStID.Text = null;

                com = new SqlCommand("SELECT OrderCode, Amount, SUM(Deposit) AS Total FROM tbPayments GROUP BY OrderCode, Amount HAVING SUM(Deposit) < Amount OR SUM(Deposit) IS NULL", d.conn);
                dap = new SqlDataAdapter(com);
                dt = new DataTable();
                dap.Fill(dt);
                cboOrdNo.Items.Clear();
                cboOrdNo.DataSource = null;
                cboOrdNo.DataSource = dt;
                cboOrdNo.DisplayMember = "OrderCode";
                cboOrdNo.ValueMember = "OrderCode";
                cboOrdNo.Text = null;

            }
            catch(Exception ex)
            {
                MessageBox.Show("Error : " + ex);
            }
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            try
            {
                if( cboOrdNo.SelectedValue.ToString() != null ||
                    cboStID.Text != null ||
                    txtDeposit.Text != null ||
                    txtTotal.Text != null
                )
                {
                    com = new SqlCommand("UpdatePay", d.conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@pd", dtp.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                    com.Parameters.AddWithValue("@ic", int.Parse(cboOrdNo.SelectedValue.ToString()));
                    com.Parameters.AddWithValue("@sid", cboStID.Text);
                    com.Parameters.AddWithValue("@fn", txtStName.Text);
                    com.Parameters.AddWithValue("@dep", float.Parse(txtDeposit.Text));
                    com.Parameters.AddWithValue("@am", float.Parse(txtTotal.Text));
                    com.ExecuteNonQuery();
                    MessageBox.Show("Payment Saved");
                    txtDeposit.Text = "";
                    txtOrdCode.Text = "";
                    txtTotal.Text = "";
                    txtStName.Text = "";
                    cboOrdNo.Text = "";
                    cboStID.Text = "";
                }
            }catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex);
            }

            var frmPaym = new frmPayments();
            frmPaym.Close();
        }

        private void cboStID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtStName.Text = cboStID.SelectedValue.ToString();
        }

        private void cboOrdNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int InvID;
            InvID = int.Parse(cboOrdNo.SelectedValue.ToString());
            Console.WriteLine(InvID);
            com = new SqlCommand("SELECT Deposit, Amount, Amount-deposit FROM dbo.tbOrders i INNER JOIN dbo.tbPayments p ON i.OrdCode = p.OrderCode WHERE i.OrdCode = " + InvID, d.conn);
            var dr = com.ExecuteReader();
            if (dr.Read())
            {
                txtDeposit.Text = dr[0].ToString();
                txtTotal.Text = dr[1].ToString();
                txtRemain.Text = dr[2].ToString();
            }
            dr.Dispose();
            com.Dispose();
        }

        private void txtDeposit_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal d, a, r;
                a = decimal.Parse(txtTotal.Text);
                d = decimal.Parse(txtDeposit.Text) ;
                txtRemain.Text = "";
                r = a - d;
                txtRemain.Text = r.ToString();
            }
            catch
            {
                // Safe exception
            }
        }
    }
}
