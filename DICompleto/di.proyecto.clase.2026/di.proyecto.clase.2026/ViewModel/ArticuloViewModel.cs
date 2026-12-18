using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios;
using di.proyecto.clase._2026.ViewModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace di.proyecto.clase._2026.ViewModel
{
    public sealed class ArticuloViewModel : ValidatableViewModel
    {
        #region Propiedades privadas

        private readonly ArticuloServicio _articuloServicio;
        private readonly ModeloArticuloServicio _modeloArticuloServicio;
        private readonly UsuarioServicio _usuarioServicio;
        private readonly DepartamentoServicio _departamentoServicio;
        private readonly EspacioServicio _espacioServicio;
        private string? _numSerie;
        private DateTime? _fecha;
        private string? _estado;
        private Usuario? _usuario;
        private Modeloarticulo? _modelo;
        private Departamento? _departamento;
        private Espacio? _espacio;
        private string? _observaciones;
        private string? _errorMessage;
        private Articulo? _dentroDe;

        private List<Modeloarticulo>? _modelos = new();
        private List<Usuario>? _usuarios = new();
        private List<Departamento>? _departamentos = new();
        private List<Espacio>? _espacios = new();
        private List<string> _estados = new();
        private List<Articulo>? _articulos = new();

        private readonly List<string> _listaEstados = new()
        {
            "Disponible",
            "Prestado",
            "En reparación",
            "Baja"
        };
        #endregion

        #region Propiedades publicas

        [Required(ErrorMessage = "El número de serie es obligatorio")]
        [StringLength(45, ErrorMessage = "El número de serie no puede tener más de 45 caracteres")]
        public string? Numserie
        {
            get => _numSerie;
            set => SetProperty(ref _numSerie, value);
        }

        public DateTime? Fecha
        {
            get => _fecha;
            set => SetProperty(ref _fecha, value);
        }

        [StringLength(45, ErrorMessage = "El estado no puede tener más de 45 caracteres")]
        public string? Estado
        {
            get => _estado;
            set => SetProperty(ref _estado, value);
        }

        public Usuario? Usuario
        {
            get => _usuario;
            set => SetProperty(ref _usuario, value);
        }

        [Required(ErrorMessage = "El modelo es obligatorio")]
        public Modeloarticulo? Modelo
        {
            get => _modelo;
            set => SetProperty(ref _modelo, value);
        }

        public Departamento? Departamento
        {
            get => _departamento;
            set => SetProperty(ref _departamento, value);
        }

        [Required(ErrorMessage = "El espacio es obligatorio")]
        public Espacio? Espacio
        {
            get => _espacio;
            set => SetProperty(ref _espacio, value);
        }

        public string? Observaciones
        {
            get => _observaciones;
            set => SetProperty(ref _observaciones, value);
        }

        public string? ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public List<Modeloarticulo>? Modelos
        {
            get => _modelos;
            set => SetProperty(ref _modelos, value);
        }

        public List<Usuario>? Usuarios
        {
            get => _usuarios;
            set => SetProperty(ref _usuarios, value);
        }

        public List<Departamento>? Departamentos
        {
            get => _departamentos;
            set => SetProperty(ref _departamentos, value);
        }

        public List<Espacio>? Espacios
        {
            get => _espacios;
            set => SetProperty(ref _espacios, value);
        }

        public List<string> Estados
        {
            get => _estados;
            set => SetProperty(ref _estados, value);
        }

        public Articulo? DentroDe
        {
            get => _dentroDe;
            set => SetProperty(ref _dentroDe, value);
        }

        public List<Articulo>? Articulos
        {
            get => _articulos;
            set => SetProperty(ref _articulos, value);
        }

        #endregion

        #region Constructor e Inicializa

        public ArticuloViewModel(
            ArticuloServicio articuloServicio,
            ModeloArticuloServicio modeloArticuloServicio,
            UsuarioServicio usuarioServicio,
            DepartamentoServicio departamentoServicio,
            EspacioServicio espacioServicio)
        {
            _articuloServicio = articuloServicio;
            _modeloArticuloServicio = modeloArticuloServicio;
            _usuarioServicio = usuarioServicio;
            _departamentoServicio = departamentoServicio;
            _espacioServicio = espacioServicio;

            // Rellena aquí los textos de estado que uses en tu proyecto
            _estados = new List<string>();
        }

        public async Task InicializaAsync()
        {
            Departamentos = await _departamentoServicio.ListAsync();
            Espacios = await _espacioServicio.ListAsync();
            Articulos = await _articuloServicio.ListAsync();
            Modelos = await _modeloArticuloServicio.ListAsync();
            Usuarios = await _usuarioServicio.ListAsync();
            Estados = _listaEstados;
            
        }

        #endregion

        #region Metodos publicos

        public async Task<bool> GuardarAsync()
        {
            bool guardado = false;
            ErrorMessage = string.Empty;
            ValidateAll();

            if (!HasErrors)
            {
                Articulo nuevoArticulo = new Articulo()
                {
                    //En la parte izquierda de la asignación están las propiedades del objeto Articulo.
                    //En la parte derecha de la asignación están las propiedades del ViewModel que están asociadas a los controles de la vista.
                    Numserie = Numserie?.Trim(),
                    Fechaalta = Fecha,
                    Usuarioalta = Usuario?.Idusuario,
                    Modelo = Modelo?.Idmodeloarticulo ?? 0,
                    Departamento = Departamento?.Iddepartamento,
                    Espacio = Espacio?.Idespacio ?? 0,
                    Observaciones = Observaciones?.Trim(),
                    Dentrode = DentroDe?.Idarticulo,
                    Estado = Estado
                };

                //Añadimos el nuevo artículo a la caché de Entity Framework para que se guarde en la base de datos cuando se llame a SaveChangesAsync.
                //Es como hacer un commit en una base de datos.
                await _articuloServicio.CrearArticuloAsync(nuevoArticulo);
                guardado = true;
            }
            else
            {
                ErrorMessage = "Por favor, corrija los errores antes de guardar.";
                MessageBox.Show("Por favor, corrija los errores antes de guardar.", "Error de validación", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return guardado;
        
        }

        #endregion
    }
}