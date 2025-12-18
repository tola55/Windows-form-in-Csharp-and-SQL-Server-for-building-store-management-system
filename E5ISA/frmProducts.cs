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
using System.Xml.Linq;

namespace E5ISA
{
    public partial class frmProducts : Form
    {
        E5 d = new E5();
        DataTable dt;
        SqlDataAdapter dap;
        SqlCommand com;
        public frmProducts()
        {
            InitializeComponent();
        }

        private void frmProducts_Load(object sender, EventArgs e)
        {
            d.Connection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {//@pn, @qty, @upis, @sup
                com = new SqlCommand("spSetProduct", d.conn);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@pn", txtName.Text);
                com.Parameters.AddWithValue("@qty", decimal.Parse(txtQty.Text));
                com.Parameters.AddWithValue("@upis", decimal.Parse(txtUpis.Text));
                com.Parameters.AddWithValue("@sup", decimal.Parse(txtSup.Text));
                com.ExecuteNonQuery();
                MessageBox.Show("New Product Added");
                txtName.Text = "";
                txtQty.Text = "";
                txtUpis.Text = "";
                txtSup.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Can't set data to supplier! Logic error." + ex);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtQty.Text = "";
            txtUpis.Text = "";
            txtSup.Text = "";
        }
    }
}
