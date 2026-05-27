using ADOSQLServer2017_ns;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TESTA_STEFANO_esDbFinale.Model;

namespace TESTA_STEFANO_esDbFinale.Controller
{
    internal class clsLettoriController
    {
        ADOSQLServer2017 ado;


        public clsLettoriController()
        {
            ado = new ADOSQLServer2017("dbBooks.mdf");
        }

        public DataTable GetLettori()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT * FROM Lettori ORDER BY idLettore";
            dt = ado.EseguiQuery(cmd);

            return dt;
        }

        public int InsertLettori(clsLettori lettore)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = $"INSERT INTO Lettori (nome, cognome, email) VALUES (@Nome, @Cognome, @Email); SELECT SCOPE_IDENTITY()";
            cmd.Parameters.AddWithValue("@Nome", lettore.Nome);
            cmd.Parameters.AddWithValue("@Cognome", lettore.Cognome);
            cmd.Parameters.AddWithValue("@Email", lettore.Email);
            return Convert.ToInt32(ado.EseguiScalar(cmd));
        }

        internal void EliminaLettore(int rigaSelezionata)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = $"DELETE FROM Lettori WHERE idLettore = @IdLettore";
            cmd.Parameters.AddWithValue("@IdLettore", rigaSelezionata);
            ado.EseguiNonQuery(cmd);
        }

        internal void ModificaLettore(clsLettori lettore)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = $"UPDATE Lettori SET nome = @Nome, cognome = @Cognome, email = @Email WHERE idLettore = @IdLettore";
            cmd.Parameters.AddWithValue("@Nome", lettore.Nome);
            cmd.Parameters.AddWithValue("@Cognome", lettore.Cognome);
            cmd.Parameters.AddWithValue("@Email", lettore.Email);
            cmd.Parameters.AddWithValue("@IdLettore", lettore.IdLettore);
            ado.EseguiNonQuery(cmd);
        }


    }
}
