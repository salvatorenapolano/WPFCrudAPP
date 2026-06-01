using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CrudAPP.Backend.Models
{
    public class Utente : INotifyPropertyChanged
    {
        private string _nome;
        private string _cognome;
        private string _email;
        private DateTime _dataNascita;

        public int Id { get; set; }

        public string Nome
        {
            get => _nome;
            set { _nome = value; OnPropertyChanged(); }
        }

        public string Cognome
        {
            get => _cognome;
            set { _cognome = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public DateTime DataNascita
        {
            get => _dataNascita;
            set { _dataNascita = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}