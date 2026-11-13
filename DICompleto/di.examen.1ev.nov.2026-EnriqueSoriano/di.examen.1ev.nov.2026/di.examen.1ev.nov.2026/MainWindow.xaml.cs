using di.examen._1ev.nov._2026.Vista.Dialogos;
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

namespace di.examen._1ev.nov._2026
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Func<Login> _loginFactory;
        public MainWindow(Func<Login> loginFactory)
        {
            InitializeComponent();
            _loginFactory = loginFactory;
        }

        private void Button_Logout(object sender, RoutedEventArgs e)
        {
            //Creo una nueva instancia de la ventana de login usando la fábrica inyectada
            Login login = _loginFactory();

            //Establezco la ventana de login como la ventana principal de la aplicación
            Application.Current.MainWindow = login;

            //Muestro la ventana de login y cierro la ventana principal
            login.Show();
            this.Close();


        }
    }
}