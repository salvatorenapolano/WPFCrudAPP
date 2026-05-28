using CrudAPP.Backend.Data;
using CrudAPP.Backend.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CrudAPP.Backend.Services
{
    public class UtenteService
    {
        private int _id = 1;

        //READ
        public List<Utente> GetAll()
        {
            return Database.Utenti;
        }

        //CREATE
        public void Add(Utente utente)
        {
            utente.Id = _id++;

            Database.Utenti.Add(utente);
        }

        //DELETE
        public void Delete(Utente utente)
        {
            Database.Utenti.Remove(utente);
        }

        //UPDATE
        public void Update(Utente utente)
        {
            //prendiamo il primo riferimento dell'utente
            //attraverso il metodo FirsOrDefault che cerca nella lista
            //attraverso la condizione x => x.Id == utente.Id
            var esistente = Database.Utenti.
                FirstOrDefault(x => x.Id == utente.Id);

            if (esistente != null)
            {
                esistente.Nome = utente.Nome;
                esistente.Cognome = utente.Cognome;
                esistente.Email = utente.Email;
                esistente.DataNascita = utente.DataNascita;
            }
        }
    }
}