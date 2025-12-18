using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace E5ISA
{
    public partial class Dashboard : Form
    {
        E5 d = new E5();
        DataTable dt;
        SqlDataAdapter dap;
        SqlCommand com;
        SqlDataReader dr;
        public Dashboard()
        {
            InitializeComponent();
        }

        public void load_query()
        {
            try
            {
                //dap = new SqlDataAdapter("SELECT MonTitle AS Month, MonIncome AS Income FROM tbIncome", d.conn);
                //dap = new SqlDataAdapter("SELECT ProName AS Name, COUNT(*) AS Total FROM tbOrderDetail GROUP BY ProName, Qty HAVING COUNT(*) > 1 ORDER BY COUNT(*) DESC", d.conn);
                dap = new SqlDataAdapter("SELECT ordCode as Code,  cusName as Name, Total FROM  tbOrders", d.conn);
                dt = new DataTable();
                dgview.DataSource = dt;
                dap.Fill(dt);
                //var query = ;

                //dap = new SqlDataAdapter("SELECT ProName AS Name, COUNT(*) AS CTN FROM tbOrderDetail GROUP BY ProName, Qty HAVING COUNT(*) > 1 ORDER BY COUNT(*) DESC", d.conn);
                //dt = new DataTable();
                //dap.Fill(dt);
                //com = new SqlCommand(query, d.conn);
                //dr = com.ExecuteReader();
                //while(dr.Read())
                //{
                //    var name = dr[0].ToString();
                //    var ctn = dr[1].ToString();
                //}
                //chart2.DataSource = dt;
                //chart2.Series["Most-Sell"].Points.AddXY("name", "ctn");

                //chart2.DataBind();
                //dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error for load query!" + ex);
            }
        }

        public void load_chartData()
        {
            //try
            //{
                var inComeDap = new SqlDataAdapter("SELECT Month(PayDate) AS Month, SUM(Deposit) AS Total FROM dbo.tbPayments GROUP BY  MONTH(PayDate)", d.conn);
                var inComeDt = new DataTable();
                inComeDap.Fill(inComeDt);

                //var impDap = new SqlDataAdapter("SELECT Month(ImpDate) AS MonthImport, SUM(Total) AS ImportInMonth FROM  dbo.tbImports GROUP BY MONTH(ImpDate)", d.conn);
                //var impDt = new DataTable();
                //impDap.Fill(impDt);

                chart1.DataSource = inComeDt;
                chart1.Series["Month"].XValueMember = "Month";
                chart1.Series["Month"].YValueMembers = "Total";
                //chart1.Series["In Stock"].XValueMember = "MonthImport";
                //chart1.Series["In Stock"].YValueMembers = "ImportInMonth";
                chart1.DataBind();
                //dr.Close();

            //}
            //catch ( Exception ex )
            //{
            //    MessageBox.Show("Error for load query!" + ex);
            //}
        }

        public void load_dataToCard()
        {
            try
            {
                SqlCommand com = new SqlCommand("spNST", d.conn);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.Add("@TIC", SqlDbType.Float).Direction = ParameterDirection.Output;
                com.Parameters.Add("@TT", SqlDbType.Int).Direction = ParameterDirection.Output;
                com.Parameters.Add("@TO", SqlDbType.Int).Direction = ParameterDirection.Output;
                com.Parameters.Add("@TC", SqlDbType.Int).Direction = ParameterDirection.Output;
                com.Parameters.Add("@TP", SqlDbType.Int).Direction = ParameterDirection.Output;
                //           @TIC MONEY OUTPUT, @TT INT OUTPUT, -- total income, total transition
                //@TO INT OUTPUT,  --total order
                //@TC INT OUTPUT, --total customer
                //@TP INT OUTPUT --total product

                com.ExecuteNonQuery();
                var totalIncome = float.Parse(com.Parameters["@TIC"].Value.ToString());
                var totalOrder = int.Parse(com.Parameters["@TO"].Value.ToString());
                var totalCustomer = int.Parse(com.Parameters["@TC"].Value.ToString());
                var totalProduct = int.Parse(com.Parameters["@TP"].Value.ToString());
                var totalTransaction = int.Parse(com.Parameters["@TT"].Value.ToString());

                // queries
                lbTotalInc.Text = totalIncome.ToString();
                lbTotalOrd.Text = totalOrder.ToString();
                lbTotalCust.Text = totalCustomer.ToString();
                lbTotalProd.Text = totalProduct.ToString();
                lbTotalPaym.Text = totalTransaction.ToString();
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to fetch data from database" + ex);
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            d.Connection();
            load_query();
            load_dataToCard();
            load_chartData();
        }

        private void openFrmStaff(object sender, MouseEventArgs e)
        {
            Form1 frmStaff = new Form1();
            frmStaff.ShowDialog();
        }

        private void openFrmCustomer(object sender, MouseEventArgs e)
        {
            FrmCustomer frmCus = new FrmCustomer();
            frmCus.ShowDialog();
        }

        private void openFrmProduct(object sender, MouseEventArgs e)
        {
            frmProducts frmPro = new frmProducts();
            frmPro.ShowDialog();
        }

        private void openFrmSupplier(object sender, MouseEventArgs e)
        {
            frmSuppliers frmSupp = new frmSuppliers();
            frmSupp.ShowDialog();
        }

        private void openFrmPayment(object sender, MouseEventArgs e)
        {
            frmPayments frmPay = new frmPayments();
            frmPay.ShowDialog();
        }

        private void openFrmImpDetail(object sender, MouseEventArgs e)
        {
            FrmImportDetail frmImp = new FrmImportDetail();
            frmImp.ShowDialog();
        }

        private void openFrmOrdDetial(object sender, MouseEventArgs e)
        {
            FrmOrderDetail frmOrd = new FrmOrderDetail();
            frmOrd.ShowDialog();
        }

        private void lbStaff_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.ShowDialog();
        }

        private void lbCus_Click(object sender, EventArgs e)
        {
            FrmCustomer frmCustomer = new FrmCustomer();
            frmCustomer.ShowDialog();
        }

        private void lbPro_Click(object sender, EventArgs e)
        {
            frmProducts frmProducts = new frmProducts();
            frmProducts.ShowDialog();
        }

        private void lbSupp_Click(object sender, EventArgs e)
        {
            frmSuppliers frmSuppliers = new frmSuppliers(); 
            frmSuppliers.ShowDialog();
        }

        private void lbPaym_Click(object sender, EventArgs e)
        {
            frmPayments frmPayments = new frmPayments();    
            frmPayments.ShowDialog();
        }

        private void lbImpDt_Click(object sender, EventArgs e)
        {
            FrmImportDetail frmImportDetail = new FrmImportDetail();
            frmImportDetail.ShowDialog();
        }

        private void lbOrdDt_Click(object sender, EventArgs e)
        {
            FrmOrderDetail frmOrderDetail = new FrmOrderDetail();
            frmOrderDetail.ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            load_query();
            load_dataToCard();
            load_chartData();
        }
    }
}
