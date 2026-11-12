using Proyecto_Examen_Practica_Enrique.Vista.Dialogos;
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

namespace Proyecto_Examen_Practica_Enrique
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //Defino un campo privado readonly para almacenar la referencia a la fábrica de instancias de Login
        private readonly Func<LoginRepaso> _loginFactory;
        private List<float> listaMovimientos = new List<float>() { 1234, 1500, -980, 1344, -670, -234, 1560, 1342, -675 };


        //Constructor que inyecta la fábrica de instancias de Login como parámetro
        public MainWindow(Func<LoginRepaso> loginFactory)
        {
            InitializeComponent();
            CargarMovimientos();

            //Almaceno la referencia a la fábrica de instancias de Login en el campo privado readonly
            _loginFactory = loginFactory;
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void CargarMovimientos()
        {
            foreach (var cantidad in listaMovimientos)
            {
                // 1. Crear el Grid contenedor de la fila (igual que tu referencia XAML)
                Grid filaGrid = new Grid();
                filaGrid.Margin = new Thickness(0, 5, 0, 5);
                filaGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                filaGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                filaGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                // 2. Crear el icono (dependiendo de si es positivo o negativo)
                Image icono = new Image
                {
                    Height = 18,
                    Margin = new Thickness(0, 0, 10, 0),
                    Source = new BitmapImage(new Uri(cantidad >= 0 ? "/Iconos/deposito.png" : "/Iconos/transferencia.png", UriKind.Relative))
                };
                Grid.SetColumn(icono, 0);

                // 3. Crear el TextBlock para el tipo (DEPÓSITO o TRANSFERENCIA)
                TextBlock txtTipo = new TextBlock
                {
                    Text = cantidad >= 0 ? "DEPÓSITO" : "TRANSFERENCIA",
                    Foreground = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontSize = 12
                };
                Grid.SetColumn(txtTipo, 1);

                // 4. Crear el TextBlock para la cantidad (Blanco si positivo, Rojo si negativo)
                TextBlock txtCantidad = new TextBlock
                {
                    Text = cantidad.ToString(),
                    Foreground = cantidad >= 0 ? Brushes.White : Brushes.Red,
                    FontWeight = FontWeights.Bold,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontSize = 12
                };
                Grid.SetColumn(txtCantidad, 2);

                // 5. Añadir los elementos al Grid de la fila
                filaGrid.Children.Add(icono);
                filaGrid.Children.Add(txtTipo);
                filaGrid.Children.Add(txtCantidad);

                // 6. Inyectar la fila completa dentro del StackPanel principal
                StackMovimientos.Children.Add(filaGrid);
            }
        }

        private void Button_Logout(object sender, RoutedEventArgs e)
        {
            //Creo una nueva instancia de la ventana de login usando la fábrica inyectada
            LoginRepaso login = _loginFactory();

            //Establezco la ventana de login como la ventana principal de la aplicación
            Application.Current.MainWindow = login;

            //Muestro la ventana de login y cierro la ventana principal
            login.Show();
            this.Close();


        }
    }
}