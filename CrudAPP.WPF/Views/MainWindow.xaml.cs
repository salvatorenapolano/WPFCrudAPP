using System.Windows;
using CrudAPP.WPF.ViewModels;

namespace CrudAPP.WPF.Views
{
    public partial class MainWindow : Window
    {
        // Il ViewModel arriva già pronto con tutti i suoi servizi dentro!
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}