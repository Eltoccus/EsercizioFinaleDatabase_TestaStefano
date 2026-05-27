using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TESTA_STEFANO_esDbFinale.Model
{
    internal class clsAutori
    {
        private int idAutore;
        private string nome;
        private string cognome;

        public clsAutori(int _idAutore, string _nome, string _cognome)
        {
            IdAutore = _idAutore;
            Nome = _nome;
            Cognome = _cognome;
        }

        public int IdAutore { get => idAutore; set => idAutore = value; }
        public string Nome { get => nome; set => nome = value; }
        public string Cognome { get => cognome; set => cognome = value; }

    }
}
