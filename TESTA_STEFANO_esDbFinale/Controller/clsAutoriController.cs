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
    internal class clsAutoriController
    {
        ADOSQLServer2017 ado;

        public clsAutoriController()
        {
            ado = new ADOSQLServer2017("dbBooks.mdf");
        }

        internal DataTable GetAutori()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT * FROM autori ORDER BY idAutore";
            DataTable dt = ado.EseguiQuery(cmd);

            return dt;
        }
        public int TrovaOInserisciAutore(string testoCompleto)
        {
            int idAutoreRisultato = -1;

            testoCompleto = testoCompleto.Trim();

            if (string.IsNullOrEmpty(testoCompleto))
                throw new Exception("Il nome dell'autore non può essere vuoto.");

            string[] parti = testoCompleto.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            string cognome = "";
            string nome = "";

            if (parti.Length == 1)
            {
                cognome = parti[0];
            }
            else
            {
                cognome = parti[0];

                for (int i = 1; i < parti.Length; i++)
                {
                    nome += parti[i];

                    if (i < parti.Length - 1)
                    {
                        nome += " ";
                    }
                }
            }

            SqlCommand cmdCerca = new SqlCommand();
            cmdCerca.CommandType = CommandType.Text;
            cmdCerca.CommandText = "SELECT idAutore FROM Autori WHERE cognome = @cognome AND nome = @nome";
            cmdCerca.Parameters.AddWithValue("@cognome", cognome);
            cmdCerca.Parameters.AddWithValue("@nome", nome);

            DataTable dt = ado.EseguiQuery(cmdCerca);

            if (dt.Rows.Count > 0)
            {
                idAutoreRisultato = Convert.ToInt32(dt.Rows[0]["idAutore"]);
            }
            else
            {
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.CommandType = CommandType.Text;
                cmdInsert.CommandText = "INSERT INTO Autori (cognome, nome) VALUES (@cognome, @nome); SELECT SCOPE_IDENTITY();";
                cmdInsert.Parameters.AddWithValue("@cognome", cognome);
                cmdInsert.Parameters.AddWithValue("@nome", nome);

                DataTable dtNuovoId = ado.EseguiQuery(cmdInsert);
                idAutoreRisultato = Convert.ToInt32(dtNuovoId.Rows[0][0]);
            }   

            return idAutoreRisultato;
        }
    }
}
