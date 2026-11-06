using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace di.proyecto.clase._2026.Vista.Dialogos
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : MetroWindow
    {
        //Defino un campo privado para almacenar la referencia a la ventana principal
        private MainWindow _mainWindow;

        //Constructor que inyecta la ventana principal como parámetro
        public Login(MainWindow mainWindow)
        {
            InitializeComponent();

            //Almaceno la referencia a la ventana principal en el campo privado
            _mainWindow = mainWindow;
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(passClaveAcceso.Password))
            {
                /*MessageBox.Show("Por favor, ingrese un nombre de usuario y una contraseña.",
                    "Error de inicio de sesión", MessageBoxButton.OK, MessageBoxImage.Error);*/

                this.ShowMessageAsync("Error de inicio de sesión", 
                    "Por favor, ingrese un nombre de usuario y una contraseña.");

            } else {

                Application.Current.MainWindow = _mainWindow;
                _mainWindow.Show();
                Close();

            }

        }
    }
}
