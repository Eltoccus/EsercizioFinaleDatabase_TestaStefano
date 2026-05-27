using System;

namespace TESTA_STEFANO_esDbFinale.Model
{
    internal class clsPrestiti
    {
        private int idPrestito;
        private DateTime dataInizio;
        private DateTime dataFine; 
        private int idLibro;
        private int idLettore;

        public clsPrestiti() { }

        public clsPrestiti(int _idPrestito, int _idLibro, int _idLettore, DateTime _dataInizio, DateTime _dataFine)
        {
            IdPrestito = _idPrestito;
            IdLibro = _idLibro;
            IdLettore = _idLettore;
            DataInizio = _dataInizio;
            DataFine = _dataFine;
        }

        public int IdPrestito
        {
            get => idPrestito;
            set
            {
                if (value > 0) idPrestito = value;
                else throw new ArgumentException("L'ID Prestito deve essere maggiore di 0.");
            }
        }

        public DateTime DataInizio { get => dataInizio; set => dataInizio = value; }
        public DateTime DataFine { get => dataFine; set => dataFine = value; }

        public int IdLibro
        {
            get => idLibro;
            set
            {
                if (value > 0) idLibro = value;
                else throw new ArgumentException("L'ID Libro deve essere maggiore di 0.");
            }
        }

        public int IdLettore
        {
            get => idLettore;
            set
            {
                if (value > 0) idLettore = value;
                else throw new ArgumentException("L'ID Lettore deve essere maggiore di 0.");
            }
        }
    }
}