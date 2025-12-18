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
    
    public partial class frmSuppliers : Form
    {
        E5 d = new E5();
        DataTable dt;
        SqlDataAdapter dap;
        SqlCommand com;
        public frmSuppliers()
        {
            InitializeComponent();
        }

        private void frmSuppliers_Load(object sender, EventArgs e)
        {
            d.Connection();
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                com = new SqlCommand("spSetSupplier", d.conn);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@sn", txtName.Text);
                com.Parameters.AddWithValue("@sad", txtAdd.Text);
                com.Parameters.AddWithValue("@scc", txtContact.Text);
                com.ExecuteNonQuery();
                MessageBox.Show("New Supplier Added");
                txtName.Text = "";
                txtAdd.Text = "";
                txtContact.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Can't set data to supplier! Logic error." + ex);
            }
        }
    }
}
