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

namespace Proyecto_Examen_Practica_Enrique.Vista.Dialogos.Mains
{
    /// <summary>
    /// Lógica de interacción para MainEjercicio5Tema3.xaml
    /// </summary>
    public partial class MainEjercicio5Tema3 : Window
    {
        public MainEjercicio5Tema3()
        {
            InitializeComponent();
        }

        private void Option_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                string mensaje = $"Has seleccionado: {btn.Content}";
                txtEstado1.Text = mensaje;
                txtEstado2.Text = mensaje;
                txtEstado3.Text = mensaje;
                txtEstado4.Text = mensaje;
                txtEstado5.Text = mensaje;
            }
        }

    }
}
