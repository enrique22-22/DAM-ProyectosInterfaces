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
    /// Lógica de interacción para MainEjercicio6Tema3.xaml
    /// </summary>
    public partial class MainEjercicio6Tema3 : Window
    {
        public MainEjercicio6Tema3()
        {
            InitializeComponent();
        }
        private void NavHeader_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                lblStatus.Text = $"Sección activa: {btn.Tag}";
            }
        }

        private void BtnAddItem_Click(object sender, RoutedEventArgs e)
        {
            lblStatus.Text = "Acción: '+ Add Item' pulsado";
        }

        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            lblStatus.Text = "Acción: Ajustes pulsado";
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void StageButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                lblStatus.Text = $"Etapa seleccionada (Your Stage): {btn.Tag}";
            }
        }

        private void TaskNavButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                lblStatus.Text = $"Bandeja de tareas seleccionada: {btn.Tag}";
            }
        }


    }
}
