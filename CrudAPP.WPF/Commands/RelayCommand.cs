using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace CrudAPP.WPF.Commands
{
    public class RelayCommand : ICommand
    {
        // Rappresenta un metodo che fa qualcosa ma non restituisce nulla (es. ExecuteAdd).
        private readonly Action<object> _execute;
        // Rappresenta un metodo di controllo che deve restituire obbligatoriamente true o false (es. CanAdd).
        private readonly Predicate<object> _canExecute;

        // Costruttore 1: Per i comandi che sono SEMPRE abilitati
        public RelayCommand(Action<object> execute) : this(execute, null)
        {
        }

        // Costruttore 2: Per i comandi che si abilitano/disabilitano in base a una logica (es. validazione)
        public RelayCommand(Action<object> execute, Predicate<object> canExecute)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        // Dice a WPF se il bottone deve essere abilitato o disabilitato
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        // Esegue l'azione vera e propria quando clicchi sul bottone
        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        // Gestisce l'aggiornamento dello stato del bottone sulla UI
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}