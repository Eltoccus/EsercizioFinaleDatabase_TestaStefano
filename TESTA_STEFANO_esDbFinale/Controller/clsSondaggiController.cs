using System;
using System.Data;
using System.Data.SqlClient;
using ADOSQLServer2017_ns;

namespace TESTA_STEFANO_esDbFinale.Controller
{
    public class clsSondaggiController
    {
        ADOSQLServer2017 ado;

        public clsSondaggiController()
        {
           ado = new ADOSQLServer2017("dbBooks.mdf");
        }

        public DataTable GetTop7Lettori()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;

            cmd.CommandText = "SELECT TOP 7 Lettori.idLettore AS [ID], " +
                              "Lettori.cognome AS [Cognome], Lettori.nome AS [Nome], " +
                              "COUNT(Prestiti.idPrestito) AS [Numero Prestiti] " +
                              "FROM Prestiti " +
                              "INNER JOIN Lettori ON Prestiti.idLettore = Lettori.idLettore " +
                              "GROUP BY Lettori.idLettore, Lettori.cognome, Lettori.nome " +
                              "ORDER BY [Numero Prestiti] DESC;";

            return ado.EseguiQuery(cmd);
        }

        public DataTable GetSociInRitardo()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;

            cmd.CommandText = "SELECT Lettori.idLettore AS [ID Lettore], Lettori.cognome AS [Cognome], Lettori.nome AS [Nome], " +
                              "Libri.idLibro AS [ID Libro], Libri.titolo AS [Titolo Libro], " +
                              "Prestiti.dataInizio AS [Data Inizio Prestito], " +
                              "DATEDIFF(day, Prestiti.dataInizio, GETDATE()) AS [Giorni di Ritardo] " +
                              "FROM Prestiti " +
                              "INNER JOIN Lettori ON Prestiti.idLettore = Lettori.idLettore " +
                              "INNER JOIN Libri ON Prestiti.idLibro = Libri.idLibro " +
                              "WHERE Prestiti.dataFine IS NULL " +
                              "AND DATEDIFF(day, Prestiti.dataInizio, GETDATE()) > 30 " +
                              "ORDER BY [Giorni di Ritardo] DESC;";

            return ado.EseguiQuery(cmd);
        }
    }
}