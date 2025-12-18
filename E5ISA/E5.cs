using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
        
namespace E5ISA
{
    public class E5 {
        public string str = "Data Source=DESKTOP-6K10DH5\\SQLEXPRESS; Initial Catalog=E5Y32025; Integrated Security=true; ";
        public SqlConnection conn;

        public void Connection() {
            SqlDependency.Stop(str);
            SqlDependency.Start(str);
            conn = new SqlConnection(str);
            conn.Open();
        }
    }
}
