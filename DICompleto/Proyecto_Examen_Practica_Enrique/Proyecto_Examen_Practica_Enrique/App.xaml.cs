using Microsoft.Extensions.DependencyInjection;
using Proyecto_Examen_Practica_Enrique.Vista.Dialogos;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Proyecto_Examen_Practica_Enrique
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        //Defino el contenedor de servicios como un campo privado readonly
        private readonly IServiceProvider _serviceProvider;

        public App()
        {
            //Definimos los servicios para añadir las clases
            //que queremos inyectar en el contenedor de servicios
            ServiceCollection services = new ServiceCollection();

            //Llamamos al método que tiene las clases que tendremos disponibles en el contenedor de servicios o de objetos en toda la aplicación
            ConfigureServices(services);

            //Construimos el proveedor de servicios
            _serviceProvider = services.BuildServiceProvider();

        }

        private static void ConfigureServices(IServiceCollection services)
        {
            //Agregamos las clases que queremos inyectar
            //en el contenedor de servicios
            services.AddTransient<LoginRepaso>();
            services.AddTransient<MainWindow>();
            services.AddTransient<Func<LoginRepaso>>(serviceProvider => () => serviceProvider.GetRequiredService<LoginRepaso>());
            services.AddTransient<Func<MainWindow>>(serviceProvider => () => serviceProvider.GetRequiredService<MainWindow>());
        }


        protected override void OnStartup(StartupEventArgs e)
        {
            //Llamamos al método base para asegurarnos de uqe la inicialización de la aplicación se realice correctamente
            base.OnStartup(e);

            //Obtenemos una instancia de la clase Login
            //desde el contenedor de servicios
            LoginRepaso login = _serviceProvider.GetRequiredService<LoginRepaso>();

            //Establecemos la ventana principal de la aplicación como la ventana de inicio de sesión
            MainWindow = login;

            //Establecemos el modo de cierre de la aplicación
            ShutdownMode = ShutdownMode.OnMainWindowClose;

            //Mostramos la ventana de inicio de sesión
            login.Show();
        }


    }

}
