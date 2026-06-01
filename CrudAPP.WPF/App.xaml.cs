using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CrudAPP.Backend.Services;
using CrudAPP.WPF.ViewModels;
using CrudAPP.WPF.Views;

namespace CrudAPP.WPF
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var serviceCollection = new ServiceCollection();

            // REGISTRAZIONE DEI SERVIZI
            // Dice al container: "Ogni volta che qualcuno chiede IUtenteService, dagli un UtenteService"
            serviceCollection.AddSingleton<IUtenteService, UtenteService>();
            
            // Registriamo anche il ViewModel e la View
            serviceCollection.AddTransient<MainViewModel>();
            serviceCollection.AddTransient<MainWindow>();

            ServiceProvider = serviceCollection.BuildServiceProvider();

            // Avviamo la finestra principale recuperandola dal container
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}
