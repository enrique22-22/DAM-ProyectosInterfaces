using di.proyecto.clase._2026.ViewModel;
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

namespace di.proyecto.clase._2026.Vista.Dialogos
{
    /// <summary>
    /// Interaction logic for DialogoArticulo.xaml
    /// </summary>
    public partial class DialogoArticulo : MetroWindow
    {
        private readonly ArticuloViewModel _articuloViewModel;
        public DialogoArticulo(ArticuloViewModel articuloViewModel)
        {
            InitializeComponent();
            _articuloViewModel = articuloViewModel;
            DataContext = _articuloViewModel;
        }

        private async void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await _articuloViewModel.InicializaAsync();
        }

        private async void btnGuardarArticulo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await _articuloViewModel.GuardarAsync();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                await this.ShowMessageAsync("ERROR DE LA BASE DE DATOS",
                    $"Error al guardar el modelo de artículo: {ex.Message}");
            }

        }
    }
}
