using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Policy;
using System.Globalization;
using static System.Net.Mime.MediaTypeNames;
using System.IO;
using System.Drawing.Imaging;

namespace E5ISA
{
    public partial class Form1 : Form
    {
        E5 d = new E5();
        SqlConnection conn = null;
        SqlDataAdapter dap;
        DataTable dt = null;
        SqlCommand com = null;
        string fp;
        byte[] photo = null;

        public Form1()
        {
            d.Connection();
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            try
            {
                dgView.DataSource = null;
                com = new SqlCommand("spGetAllStaff", d.conn);
                com.CommandType = CommandType.StoredProcedure;

                SqlDependency dep = new SqlDependency();
                dep.OnChange += new OnChangeEventHandler(Onchange);

                SqlDataAdapter dap = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                dap.Fill(dt);

                dgView.DataSource = dt;

                DataGridViewImageColumn img = new DataGridViewImageColumn();
                img = (DataGridViewImageColumn)dgView.Columns["Photo"];
                img.ImageLayout = DataGridViewImageCellLayout.Zoom;

            }catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex);
            }

        }
        public void Onchange(object sender, SqlNotificationEventArgs e)
        {
            if(this.InvokeRequired)
            {
                dgView.BeginInvoke(new MethodInvoker(LoadData));
            }
            else
            {
                LoadData();
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();

        }

       
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                (dgView.DataSource as DataTable).DefaultView.RowFilter = string.Format(
                    "FullName LIKE '%{0}%' OR CONVERT(StaffID, 'System.String') LIKE '%{0}%'", txtSearch.Text);
            }catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            OpenFileDialog fd = new OpenFileDialog();
            fd.Filter = "JPEG FILE| *.jpg; *.jpeg|PNG FILE|*.png|BMP FILE|*.bmp";
            fd.Title = "Open an image...";
            if(fd.ShowDialog() == DialogResult.OK)
            {
                fp = fd.FileName;
                //pic.Image = Image.FromFile(fp)
                pic.Image = System.Drawing.Image.FromFile(fp);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                var salary = Decimal.Parse(txtSal.Text, System.Globalization.NumberStyles.Currency);
                com = new SqlCommand("spSetStaff", d.conn);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@id", txtID.Text);
                com.Parameters.AddWithValue("@fn", txtName.Text);
                if (rdbF.Checked == true)
                {
                    com.Parameters.AddWithValue("@g", "F");
                }
                else
                    com.Parameters.AddWithValue("@g", "M");
                com.Parameters.AddWithValue("@db", dtpDob.Value.ToString("yyyy-MM-dd"));
                com.Parameters.AddWithValue("@po", txtPos.Text);
                com.Parameters.AddWithValue("@sa", salary);
                com.Parameters.AddWithValue("@sw", 0);

                if(fp != null)
                {
                    photo = File.ReadAllBytes(fp);
                    com.Parameters.AddWithValue("@ph", photo);
                }
                com.ExecuteNonQuery();
                com.Dispose();
                MessageBox.Show("Add new staff successful.");
                fp = null;
            }catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex);
            }
        }

        private void dgView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int i;
                if (dgView.RowCount > 0)
                {
                    //MessageBox.Show("Row : " + dgView.RowCount);
                    i = e.RowIndex;
                    if(dgView.RowCount < 0) return;
                    DataGridViewRow row = dgView.Rows[i];
                    txtID.Text = row.Cells[0].Value.ToString();
                    txtName.Text = row.Cells[1].Value.ToString();
                    if (row.Cells[2].Value.ToString()  ==  "F")
                    {
                        rdbF.Checked = true;
                    }
                    else
                    {
                        rdbM.Checked = true;
                    }
                    dtpDob.CustomFormat = "dd/MM/yyyy";
                    dtpDob.Text = row.Cells[3].Value.ToString();
                    txtPos.Text = row.Cells[4].Value.ToString();
                    txtSal.Text = string.Format("{0:c}", row.Cells[5].Value);

                    // read byte from datagridview
                    photo = (byte[])row.Cells[7].Value;
                    MemoryStream ms = new MemoryStream(photo);
                    //pic.Image = Image.FromStream(ms);
                    pic.Image = null;
                    pic.Image = System.Drawing.Image.FromStream(ms);
                    
                }

            }
            catch { }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                com = new SqlCommand("spDeleteStaff", d.conn);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@id", txtID.Text);
                com.ExecuteNonQuery();
                MessageBox.Show("Delete....");
            }catch (Exception ex)
            {
                MessageBox.Show("Error ! " + ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            //try
            //{
                var salary = Decimal.Parse(txtSal.Text, System.Globalization.NumberStyles.Currency);
                com = new SqlCommand("spUpdateStaff", d.conn);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@id", txtID.Text);
                com.Parameters.AddWithValue("@fn", txtName);
                if (rdbF.Checked == true && rdbM.Checked == false)
                {
                    com.Parameters.AddWithValue("@g", "F");
                    
                    MessageBox.Show("check female");
                }
                else if(rdbM.Checked == true && rdbF.Checked == false)
                {
                    com.Parameters.AddWithValue("@g", "M");
                    MessageBox.Show("check male");
                }
                com.Parameters.AddWithValue("@db", dtpDob);
                com.Parameters.AddWithValue("@po", txtPos.Text);
                com.Parameters.AddWithValue("@sa", salary);
                com.Parameters.AddWithValue("@sw", 0);
                if (fp != null)
                {
                    photo = File.ReadAllBytes(fp);
                    com.Parameters.AddWithValue("@ph", photo);
                }
                MessageBox.Show("Info : " + txtID.Text + " " + txtName.Text + " " + rdbF.Text +  " "+ rdbM.Text + "" + dtpDob.Text + " " + txtPos.Text + " " + txtSal.Text + " ");
                //com.ExecuteNonQuery();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error : " + ex);
            //}
        }

        private void btnShowPro_Click(object sender, EventArgs e)
        {
            
            //MessageBox.Show("Number of Product " + n + " ,Total of Quantity " + s +" ,Total Sale " + t);

        }    
    }
}
