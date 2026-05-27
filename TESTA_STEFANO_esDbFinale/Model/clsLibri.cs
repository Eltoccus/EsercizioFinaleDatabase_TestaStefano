using System;
using System.Text.RegularExpressions;

namespace TESTA_STEFANO_esDbFinale.Model
{
    internal class clsLibri
    {
        private int idLibro;
        private string titolo;
        private int numeroPagine;
        private bool disponibile;
        private string casaEditrice;
        private int idGenere; 

        public clsLibri( string _titolo, int _numeroPagine, bool _disponibile, string _casaEditrice, int _idGenere)
        {
            Titolo = _titolo;
            NumeroPagine = _numeroPagine;
            Disponible = _disponibile;
            CasaEditrice = _casaEditrice;
            IdGenere = _idGenere;
        }
        public clsLibri(int _idLibro, string _titolo, int _numeroPagine, bool _disponibile, string _casaEditrice, int _idGenere)
        {
            idLibro = _idLibro;
            Titolo = _titolo;
            NumeroPagine = _numeroPagine;
            Disponible = _disponibile;
            CasaEditrice = _casaEditrice;
            IdGenere = _idGenere;
        }

        public int IdLibro { get => idLibro; }
        public string Titolo { get => titolo; set => titolo = value; }

        public int NumeroPagine
        {
            get => numeroPagine;
            set
            {
                if (value > 0)
                {
                    numeroPagine = value;
                }
                else
                {
                    throw new ArgumentException("Il numero di pagine deve essere un numero intero positivo.");
                }
            }
        }

        public bool Disponible { get => disponibile; set => disponibile = value; }

        public string CasaEditrice
        {
            get => casaEditrice;
            set
            {
                // Accetta lettere, spazi e apostrofi (minimo 2 caratteri)
                if (!string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^[\w'\s]{2,}$"))
                {
                    casaEditrice = value;
                }
                else
                {
                    throw new ArgumentException("Il nome della casa editrice deve contenere almeno 2 caratteri validi.");
                }
            }
        }

        public int IdGenere { get => idGenere; set => idGenere = value; }
    }
}