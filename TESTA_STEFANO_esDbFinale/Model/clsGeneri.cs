using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TESTA_STEFANO_esDbFinale.Model
{
    internal class clsGeneri
    {
        private int idGenere;
        private string genere;

        public clsGeneri(int _idGenere, string _genere)
        {
            IdGenere = _idGenere;
            Genere = _genere;
        }

        public int IdGenere { get => idGenere; set => idGenere = value; }
        public string Genere { get => genere; set => genere = value; }

    }
}
