using ADOSQLServer2017_ns;
using System;
using System.Data;
using System.Data.SqlClient;
using TESTA_STEFANO_esDbFinale.Model;

namespace TESTA_STEFANO_esDbFinale.Controller
{
    internal class clsLibriController
    {
        private ADOSQLServer2017 ado;

        public clsLibriController()
        {
            ado = new ADOSQLServer2017("dbBooks.mdf");
        }

        public DataTable GetLibri()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;

            // Query normalissima senza funzioni strane
            cmd.CommandText = "SELECT Libri.idLibro, Libri.titolo, Libri.numeroPagine, Libri.disponibile, " +
                              "Libri.casaEditrice, Libri.idGenere, Autori.cognome, Autori.nome " +
                              "FROM Libri " +
                              "INNER JOIN Scrive ON Libri.idLibro = Scrive.IdLibro " +
                              "INNER JOIN Autori ON Scrive.IdAutore = Autori.idAutore " +
                              "ORDER BY Libri.idLibro";

            return ado.EseguiQuery(cmd);
        }

        public DataTable GetLibri(bool disponibili)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT * FROM Libri WHERE disponibile = @disponibile ORDER BY idLibro";
            cmd.Parameters.AddWithValue("@disponibile", disponibili ? 1 : 0);
            return ado.EseguiQuery(cmd);
        }


        /// <summary>
        /// Inserisce un nuovo libro nel database.
        /// </summary>
        public void InserisciLibro(clsLibri libro, int idAutore)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;

            cmd.CommandText = "INSERT INTO Libri (titolo, numeroPagine, disponibile, casaEditrice, idGenere) " +
                              "VALUES (@titolo, @pagine, @dispo, @casa, @idGenere); " +
                              "SELECT SCOPE_IDENTITY();";

            cmd.Parameters.AddWithValue("@titolo", libro.Titolo); 
            cmd.Parameters.AddWithValue("@pagine", libro.NumeroPagine);
            cmd.Parameters.AddWithValue("@dispo", libro.Disponible);
            cmd.Parameters.AddWithValue("@casa", libro.CasaEditrice);
            cmd.Parameters.AddWithValue("@idGenere", libro.IdGenere);

            DataTable dtIdLibro = ado.EseguiQuery(cmd);
            int idLibroAppenaInserito = Convert.ToInt32(dtIdLibro.Rows[0][0]);

            SqlCommand cmdScrive = new SqlCommand();
            cmdScrive.CommandType = CommandType.Text;
            cmdScrive.CommandText = "INSERT INTO Scrive (IdLibro, IdAutore) VALUES (@idLibro, @idAutore);";
            cmdScrive.Parameters.AddWithValue("@idLibro", idLibroAppenaInserito);
            cmdScrive.Parameters.AddWithValue("@idAutore", idAutore);

            ado.EseguiNonQuery(cmdScrive);
        }

        /// <summary>
        /// Modifica un libro esistente nel database partendo dal suo ID.
        /// </summary>
        public void ModificaLibro(clsLibri libro, int idAutore)
        {
            SqlCommand cmdLibro = new SqlCommand();
            cmdLibro.CommandType = CommandType.Text;
            cmdLibro.CommandText = "UPDATE Libri SET titolo = @titolo, numeroPagine = @pagine, " +
                                  "disponibile = @dispo, casaEditrice = @casa, idGenere = @idGenere " +
                                  "WHERE idLibro = @idLibro;";

            cmdLibro.Parameters.AddWithValue("@titolo", libro.Titolo);
            cmdLibro.Parameters.AddWithValue("@pagine", libro.NumeroPagine);
            cmdLibro.Parameters.AddWithValue("@dispo", libro.Disponible);
            cmdLibro.Parameters.AddWithValue("@casa", libro.CasaEditrice);
            cmdLibro.Parameters.AddWithValue("@idGenere", libro.IdGenere);
            cmdLibro.Parameters.AddWithValue("@idLibro", libro.IdLibro); // L'ID del libro da modificare
            ado.EseguiNonQuery(cmdLibro);

            SqlCommand cmdScrive = new SqlCommand();
            cmdScrive.CommandType = CommandType.Text;
            cmdScrive.CommandText = "UPDATE Scrive SET IdAutore = @idAutore WHERE IdLibro = @idLibro;";
            cmdScrive.Parameters.AddWithValue("@idAutore", idAutore);
            cmdScrive.Parameters.AddWithValue("@idLibro", libro.IdLibro);
            ado.EseguiNonQuery(cmdScrive);
        }

        /// <summary>
        /// Elimina un libro dal database partendo dal suo ID.
        /// </summary>
        public void EliminaLibro(int idLibro)
        {
            SqlCommand cmdScrive = new SqlCommand();
            cmdScrive.CommandType = CommandType.Text;
            cmdScrive.CommandText = "DELETE FROM Scrive WHERE IdLibro = @idLibro;";
            cmdScrive.Parameters.AddWithValue("@idLibro", idLibro);
            ado.EseguiNonQuery(cmdScrive);

            SqlCommand cmdLibro = new SqlCommand();
            cmdLibro.CommandType = CommandType.Text;
            cmdLibro.CommandText = "DELETE FROM Libri WHERE idLibro = @idLibro;";
            cmdLibro.Parameters.AddWithValue("@idLibro", idLibro);
            ado.EseguiNonQuery(cmdLibro);
        }

        internal DataTable GetLibriDisponibiliPerVisualizzazione(int idAutore, int idGenere)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;

            string sql = "SELECT Libri.idLibro AS [Codice Libro], Libri.titolo AS [Titolo], Autori.cognome AS [Cognome Autore], Generi.genere AS [Genere] " +
                         "FROM Libri " +
                         "INNER JOIN Generi ON Libri.idGenere = Generi.idGenere " +
                         "INNER JOIN Scrive ON Libri.idLibro = Scrive.IdLibro " +
                         "INNER JOIN Autori ON Scrive.IdAutore = Autori.idAutore " +
                         "WHERE Libri.disponibile = 1 ";

            if (idAutore > 0)
            {
                sql += "AND Autori.idAutore = @idAutore ";
                cmd.Parameters.AddWithValue("@idAutore", idAutore);
            }

            if (idGenere > 0)
            {
                sql += "AND Generi.idGenere = @idGenere ";
                cmd.Parameters.AddWithValue("@idGenere", idGenere);
            }

            sql += "ORDER BY Libri.idLibro";
            cmd.CommandText = sql;

            return ado.EseguiQuery(cmd);
        }
    }
}