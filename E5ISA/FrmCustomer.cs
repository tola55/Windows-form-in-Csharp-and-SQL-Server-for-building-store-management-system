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
    public partial class FrmCustomer : Form
    {
        E5 d = new E5();
        DataTable dt;
        SqlDataAdapter dap;
        SqlCommand com;
        public FrmCustomer()
        {
            InitializeComponent();
        }

        private void FrmCustomer_Load(object sender, EventArgs e)
        {
            d.Connection();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                com = new SqlCommand("spSetCustomer", d.conn);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@cn", txtName.Text);
                com.Parameters.AddWithValue("@cct", txtContact.Text);
                com.ExecuteNonQuery();
                MessageBox.Show("New Customer added.");
                txtName.Text = "";
                txtContact.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add new customer! Logic error." + ex);
            }
        }
    }
}
