using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es24._6
{
    internal class Amico
    {
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string Indirizzo { get; set; }
        public string NumeroTelefono { get; set; }
        public string Email { get; set; }

        public Amico(string nome, string cognome, string indirizzo, string numeroTelefono, string email)
        {
            Nome = nome;
            Cognome = cognome;
            Indirizzo = indirizzo;
            NumeroTelefono = numeroTelefono;
            Email = email;
        }
        public Amico()
        {
        }
        public override string ToString()
        {
            return $"Nome: {Nome}, Cognome: {Cognome}, Indirizzo: {Indirizzo}, Numero di Telefono: {NumeroTelefono}, Email: {Email}";
        }
        public static Amico Parse(string input)
        {
            string[] parts = input.Split(',');
            if (parts.Length != 5)
            {
                throw new FormatException("Input non valido");
            }
            return new Amico(parts[0], parts[1], parts[2], parts[3], parts[4]);
        }
        public static bool TryParse(string input, out Amico amico)
        {
            try
            {
                amico = Parse(input);
                return true;
            }
            catch (FormatException)
            {
                amico = null;
                return false;
            }
        }
    }

}

