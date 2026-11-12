using System;
using System.Collections.Generic;
using System.Linq;
using MahApps.Metro.Controls;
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

namespace Proyecto_Examen_Practica_Enrique.Vista.Dialogos
{
    /// <summary>
    /// Lógica de interacción para LoginRepaso.xaml
    /// </summary>
    public partial class LoginRepaso : MetroWindow
    {

        //Defino un campo privado para almacenar la referencia a la ventana principal
        private MainWindow _mainWindow;

        //Constructor que inyecta la ventana principal como parámetro
        public LoginRepaso(MainWindow mainWindow)
        {
            InitializeComponent();

            //Almaceno la referencia a la ventana principal en el campo privado
            _mainWindow = mainWindow;
        }

        
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtPassword.Password))
            {
                MessageBox.Show("Por favor, ingrese un nombre de usuario y una contraseña.",
                    "Error de inicio de sesión", MessageBoxButton.OK, MessageBoxImage.Error);


            }
            else
            {

                Application.Current.MainWindow = _mainWindow;
                _mainWindow.Show();
                Close();

            }

        }
        
    }
}
