using System;
using System.Text.RegularExpressions;

namespace TESTA_STEFANO_esDbFinale.Model
{
    internal class clsLettori
    {
        private int idLettore;
        private string nome;
        private string cognome;
        private string email;

        public clsLettori(int _idLettore, string _nome, string _cognome, string _email)
        {
            IdLettore = _idLettore;
            Nome = _nome;
            Cognome = _cognome;
            Email = _email;
        }

        public clsLettori(string _nome, string _cognome, string _email)
        {
            Nome = _nome;
            Cognome = _cognome;
            Email = _email;
        }

        public int IdLettore { get => idLettore; set => idLettore = value; }

        public string Nome
        {
            get => nome;
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^[a-z'\sòàèùì]{2,}$", RegexOptions.IgnoreCase))
                {
                    nome = value;
                }
                else
                {
                    throw new ArgumentException("Il nome deve essere di almeno 2 caratteri.");
                }
            }
        }

        public string Cognome
        {
            get => cognome;
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^[a-z'\s]{2,}$", RegexOptions.IgnoreCase))
                {
                    cognome = value;
                }
                else
                {
                    throw new ArgumentException("Il cognome deve essere di almeno 2 caratteri.");
                }
            }
        }

        public string Email
        {
            get => email;
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^[\w.\-]+@[\w\-]+\.[a-z]{2,}$", RegexOptions.IgnoreCase))
                {
                    email = value;
                }
                else
                {
                    throw new ArgumentException("Email non valida.");
                }
            }
        }
    }
}