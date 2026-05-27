using ADOSQLServer2017_ns;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TESTA_STEFANO_esDbFinale.Controller
{
    internal class clsGeneriController
    {
        ADOSQLServer2017 ado;

        public clsGeneriController()
        {
            ado = new ADOSQLServer2017("dbBooks.mdf");
        }

        internal DataTable GetGeneri()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT * FROM generi ORDER BY idGenere";
            DataTable dt = ado.EseguiQuery(cmd);

            return dt;
        }
    }
}
