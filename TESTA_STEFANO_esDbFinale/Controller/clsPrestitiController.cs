using ADOSQLServer2017_ns;
using System;
using System.Data;
using System.Data.SqlClient;

namespace TESTA_STEFANO_esDbFinale.Controller
{
    internal class clsPrestitiController
    {
        private ADOSQLServer2017 ado;

        public clsPrestitiController()
        {
            ado = new ADOSQLServer2017("dbBooks.mdf");
        }

        public void InserisciPrestitoConControllo(int idLettore, int idLibro)
        {
            SqlCommand cmdConta = new SqlCommand();
            cmdConta.CommandType = CommandType.Text;
            cmdConta.CommandText = "SELECT idPrestito FROM Prestiti WHERE idLettore = @idLettore AND dataFine IS NULL";
            cmdConta.Parameters.AddWithValue("@idLettore", idLettore);

            DataTable dt = ado.EseguiQuery(cmdConta);

            if (dt.Rows.Count >= 3)
            {
                throw new Exception("Il lettore ha già 3 libri in prestito.");
            }
            else
            {
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.CommandType = CommandType.Text;
                cmdInsert.CommandText = "INSERT INTO Prestiti (idLibro, idLettore, dataInizio, dataFine) VALUES (@idLibro, @idLettore, GETDATE(), NULL); " +
                                        "UPDATE Libri SET disponibile = 0 WHERE idLibro = @idLibro;";

                cmdInsert.Parameters.AddWithValue("@idLibro", idLibro);
                cmdInsert.Parameters.AddWithValue("@idLettore", idLettore);

                ado.EseguiNonQuery(cmdInsert);
            }

        }

        internal object GetPrestitiAttivi(int idLettore, string cognome, string nome)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;

            string sql = "SELECT Prestiti.idPrestito, Prestiti.idLibro, Libri.titolo AS [Titolo Libro], " +
                         "Lettori.idLettore AS [ID Lettore], Lettori.cognome AS [Cognome], Lettori.nome AS [Nome], " +
                         "Prestiti.dataInizio AS [Data Inizio] " +
                         "FROM Prestiti " +
                         "INNER JOIN Lettori ON Prestiti.idLettore = Lettori.idLettore " +
                         "INNER JOIN Libri ON Prestiti.idLibro = Libri.idLibro " +
                         "WHERE Prestiti.dataFine IS NULL ";

            if (idLettore > 0)
            {
                sql += "AND Lettori.idLettore = @idLettore ";
                cmd.Parameters.AddWithValue("@idLettore", idLettore);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(cognome))
                {
                    sql += "AND Lettori.cognome LIKE @cognome ";
                    cmd.Parameters.AddWithValue("@cognome", "%" + cognome.Trim() + "%");
                }
                if (!string.IsNullOrWhiteSpace(nome))
                {
                    sql += "AND Lettori.nome LIKE @nome ";
                    cmd.Parameters.AddWithValue("@nome", "%" + nome.Trim() + "%");
                }
            }

            sql += "ORDER BY Prestiti.dataInizio DESC";
            cmd.CommandText = sql;

            return ado.EseguiQuery(cmd);
        }

        internal void RegistraRestituzione(int idPrestito, int idLibro)
        {
            SqlCommand cmdPrestito = new SqlCommand();
            cmdPrestito.CommandType = CommandType.Text;

            cmdPrestito.CommandText = "UPDATE Prestiti SET dataFine = GETDATE() WHERE idPrestito = @idPrestito;";
            cmdPrestito.Parameters.AddWithValue("@idPrestito", idPrestito);
            ado.EseguiNonQuery(cmdPrestito);

            SqlCommand cmdLibro = new SqlCommand();
            cmdLibro.CommandType = CommandType.Text;
            cmdLibro.CommandText = "UPDATE Libri SET disponibile = 1 WHERE idLibro = @idLibro;"; 
            cmdLibro.Parameters.AddWithValue("@idLibro", idLibro);
            ado.EseguiNonQuery(cmdLibro);
        }
    }
}