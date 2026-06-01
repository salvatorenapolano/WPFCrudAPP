using CrudAPP.Backend.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CrudAPP.Backend.Services
{
    public interface IUtenteService
    {
        List<Utente> GetAll();
        void Add(Utente utente);
        void Update(Utente utente);
        void Delete(int id);
    }
}
