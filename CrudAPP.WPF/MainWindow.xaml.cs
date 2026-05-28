using CrudAPP.Backend.Data;
using CrudAPP.Backend.Models;
using CrudAPP.Backend.Services;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CrudAPP.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Service backend
        private readonly UtenteService _utenteService = new UtenteService();

        //Utente selezionato
        private Utente _utenteSelezionato;

        public MainWindow()
        {
            InitializeComponent();
            CaricaUtenti();
        }

        //Caricamento Utenti dalla lista
        //Aggiorniamo la nostra DataGrid prendendo gli utenti dalla lista
        public void CaricaUtenti()
        {
            //reset dell'UI + caricamento dati aggiornati
            dgUtenti.ItemsSource = null;
            dgUtenti.ItemsSource = _utenteService.GetAll();
        }

        //PULIZIA CAMPI
        public void PulisciCampi()
        {
            txtNome.Text = "";
            txtCognome.Text = "";
            txtEmail.Text = "";
        }

        // SELEZIONE DATAGRID
        public void dgUtenti_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Prendi l’elemento selezionato nella tabella e trasformalo in un Utente
            //SelectedItem è di tipo Object
            //Facciamo un cast, per convertire l'oggetto in un Utente
            _utenteSelezionato = (Utente)dgUtenti.SelectedItem;

            if (_utenteSelezionato != null)
            {
                txtNome.Text = _utenteSelezionato.Nome;
                txtCognome.Text = _utenteSelezionato.Cognome;
                txtEmail.Text = _utenteSelezionato.Email;
            }
        }


        //## CRUD BOTTONI ##
        //##

        //Bottone Aggiungi

        //E' un evento WPF avente come parametri:
        //object sender => è il controllo che ha generato l'evento (in questo caso il Button)
        //RoutedEventArgs e => contiene informazioni sull'evento (click, propagazione etc..)
        public void btnAggiungi_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNome.Text) || string.IsNullOrEmpty(txtCognome.Text))
            {
                MessageBox.Show("Inserisci nome e cognome dell'utente");
                return;
            }

            Utente nuovoUtente = new Utente
            {
                Nome = txtNome.Text,
                Cognome = txtCognome.Text,
                Email = txtEmail.Text,
                DataNascita = dpDataNascita.SelectedDate ?? DateTime.Now
            };
            _utenteService.Add(nuovoUtente);
            CaricaUtenti();
            PulisciCampi();

            lblContatore.Text = $"{Database.Utenti.Count} utenti";

        }

        //Bottone Modifica
        public void btnModifica_Click(object sender, RoutedEventArgs e)
        {
            if (_utenteSelezionato == null)
            {
                MessageBox.Show("Seleziona un utente");
                return;
            }
            Utente utenteModificato = new Utente
            {
                Id = _utenteSelezionato.Id,
                Nome = txtNome.Text,
                Cognome = txtCognome.Text,
                Email = txtEmail.Text,
                DataNascita = dpDataNascita.SelectedDate ?? DateTime.Now
            };

            _utenteService.Update(utenteModificato);

            CaricaUtenti();

            PulisciCampi();

            lblContatore.Text = $"{Database.Utenti.Count} utenti";
        }

        //Bottone Cancella
        public void btnElimina_Click(object sender, RoutedEventArgs e)
        {
            if (_utenteSelezionato == null)
            {
                MessageBox.Show("Seleziona un utente");
                return;
            }

            _utenteService.Delete(_utenteSelezionato);

            CaricaUtenti();

            PulisciCampi();

            lblContatore.Text = $"{Database.Utenti.Count} utenti";
        }
    }
}