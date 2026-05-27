using System;
using System.Collections.Generic;
using System.Text;

namespace CrudAPP.Backend.Models
{
    public class Utente
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public string Cognome { get; set; }

        public string Email { get; set; }

        public DateTime DataNascita { get; set; }
    }
}
