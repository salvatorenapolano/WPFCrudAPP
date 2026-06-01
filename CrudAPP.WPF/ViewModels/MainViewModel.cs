using CrudAPP.Backend.Models;
using CrudAPP.Backend.Services;
using CrudAPP.WPF.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace CrudAPP.WPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IUtenteService _utenteService;

        // Proprietà per il Form
        //# Two-Way Data Binding (collegamento bidirezionale dei dati). #

        // Serve a fare in modo che ogni volta che l'utente scrive qualcosa nella TextBox dell'interfaccia grafica(UI),
        // quel valore venga salvato nel backend e, viceversa, se il backend modifica il valore, la UI si aggiorni istantaneamente.

        // La variabile private _nome è dove viene conservato il nome inserito dall'utente.
        // Serve solo a conservare il dato al sicuro (storage interno).
        private string _nome;

        // La variabile pubblica Nome è collegata attraverso la Binding Nome presente nel MainWindow.xaml così come
        // UpdateSourceTrigger=PropertyChanged serve per inviare il dato immediatamente, ogni singola volta che una lettera viene aggiunta o rimossa.
        // Quindi il value è il valore presente nella TextBox
        public string Nome
        {
            get => _nome;

            // SET:

            // Prende il valore che è appena stato inserito (rappresentato dalla parola chiave nativa value).
            // e lo memorizza nella variabile privata (campo) _nome.
            
            // OnPropertyChanged(); => Notifica alla WPF che è stato cambiato il valore e aggiorna
            // istantaneamente la TextBox, le tabelle, i testi e qualsiasi altra cosa sia legata a quel campo.
            set { _nome = value; OnPropertyChanged(); }
        }

        private string _cognome;
        public string Cognome { get => _cognome; set { _cognome = value; OnPropertyChanged(); } }

        private string _email;
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }

        private DateTime? _dataNascita = DateTime.Now;
        public DateTime? DataNascita { get => _dataNascita; set { _dataNascita = value; OnPropertyChanged(); } }

        // Elemento Selezionato nella DataGrid
        private Utente _selectedUtente;
        // Collegato attraverso il MainWindow.xaml con SelectedItem
        public Utente SelectedUtente
        {
            get => _selectedUtente;
            set
            {
                _selectedUtente = value;
                OnPropertyChanged();
                PopolaFormDaSelezionato();
            }
        }

        // Se dal codice del ViewModel aggiungi un nuovo utente alla List, la lista in memoria si aggiorna,
        // ma la DataGrid sullo schermo rimane identica a prima. Non si accorge di nulla.
        
        // La ObservableCollection risolve esattamente questo problema.
        // È una lista speciale che "parla" costantemente con l'interfaccia grafica.
        // Ogni volta che la lista subisce una modifica, L'Osbservable lancia un segnale radio verso la UI.
        // Collection è un contenitore di oggetti, esattamente come un array o una List.
        public ObservableCollection<Utente> Utenti { get; set; }

        // oppure con una lambda sarebbe: public string Contatore => $"Totale: {Utenti.Count}";
        public string Contatore
        {
            get
            {
                return $"Utenti: {Utenti.Count}";
            }
        }

        // Comandi
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        // COSTRUTTORE PARAMETRIZZATO (Dependency Injection)
        public MainViewModel(IUtenteService utenteService)
        {
            // Il servizio viene "iniettato" dall'esterno e salvato nella variabile
            _utenteService = utenteService;
            Utenti = new ObservableCollection<Utente>(_utenteService.GetAll());

            // Inizializzazione comandi con validazione logica
            AddCommand = new RelayCommand(ExecuteAdd, CanAdd);
            EditCommand = new RelayCommand(ExecuteEdit, CanEditOrDelete);
            DeleteCommand = new RelayCommand(ExecuteDelete, CanEditOrDelete);
        }

        //## VALIDAZIONE ##

        //Metodo serve a controllare se il bottone aggiungi
        //deve essere abilitato o disabilitati sullo schermo
        //ritorna true se Nome, Cognome ed Email non sono null.
        private bool CanAdd(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Nome) &&
                   !string.IsNullOrWhiteSpace(Cognome) &&
                   !string.IsNullOrWhiteSpace(Email);
        }

        private void ExecuteAdd(object parameter)
        {
            var nuovoUtente = new Utente
            {
                Nome = Nome,
                Cognome = Cognome,
                Email = Email,
                DataNascita = DataNascita ?? DateTime.Now
            };

            _utenteService.Add(nuovoUtente);
            Utenti.Add(nuovoUtente);
            ResetForm();
        }

        //## VALIDAZIONE ##

        // Metodo serve a controllare se i bottoni modifica e elimina devono
        // essere abilitati o disabilitati sullo schermo
        // ritorna true se SelectedUtente non è null
        private bool CanEditOrDelete(object parameter)
        {
            return SelectedUtente != null;
        }

        private void ExecuteEdit(object parameter)
        {
            if (SelectedUtente == null) return;

            // Avendo implementato INotifyPropertyChanged nella classe Utente,
            // queste modifiche scateneranno autonomamente la notifica alla DataGrid!
            SelectedUtente.Nome = Nome;
            SelectedUtente.Cognome = Cognome;
            SelectedUtente.Email = Email;
            SelectedUtente.DataNascita = DataNascita ?? DateTime.Now;

            _utenteService.Update(SelectedUtente);

            ResetForm();
        }

        // Cancellamento
        private void ExecuteDelete(object parameter)
        {
            if (SelectedUtente == null) return;

            _utenteService.Delete(SelectedUtente.Id);
            Utenti.Remove(SelectedUtente);
            ResetForm();
        }

        private void PopolaFormDaSelezionato()
        {
            if (SelectedUtente == null) return;
            Nome = SelectedUtente.Nome;
            Cognome = SelectedUtente.Cognome;
            Email = SelectedUtente.Email;
            DataNascita = SelectedUtente.DataNascita;
        }

        private void ResetForm()
        {
            Nome = string.Empty;
            Cognome = string.Empty;
            Email = string.Empty;
            DataNascita = DateTime.Now;
            SelectedUtente = null;
            OnPropertyChanged(nameof(Contatore));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}