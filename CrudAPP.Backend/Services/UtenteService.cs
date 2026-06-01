using CrudAPP.Backend.Data;
using CrudAPP.Backend.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CrudAPP.Backend.Services
{
    public class UtenteService : IUtenteService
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
        public void Delete(int id)
        {
            // Cerchiamo l'utente che ha l'ID passato come parametro
            var utenteDaEliminare = Database.Utenti.FirstOrDefault(x => x.Id == id);

            // Se lo troviamo, lo rimuoviamo definitivamente dalla lista del Database
            if (utenteDaEliminare != null)
            {
                Database.Utenti.Remove(utenteDaEliminare);
            }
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