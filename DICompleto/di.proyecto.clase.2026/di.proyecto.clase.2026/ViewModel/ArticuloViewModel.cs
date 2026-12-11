using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios;
using di.proyecto.clase._2026.Servicios.Interfaces;
using di.proyecto.clase._2026.ViewModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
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
        private readonly DepartamentoServicio _departamentoServicio;
        private readonly EspacioServicio _espacioServicio;
        private readonly ModeloArticuloServicio _modeloArticuloServicio;
        private readonly UsuarioServicio _usuarioServicio;

        private string _numSerie;
        private DateTime _fechaAlta;
        private Usuario? _usuarioAlta;
        private Modeloarticulo? _modeloArticulo;
        private Departamento? _departamento;
        private Espacio _espacio;
        private string? _observaciones;
        private Articulo? _dentroDe;
        private string? _estado;

        private List<Departamento>? _listaDepartamentos;
        private List<Espacio>? _listaEspacios;
        private List<Articulo>? _listaArticulos;
        private List<Modeloarticulo>? _listaModelosArticulos;  
        private List<Usuario>? _listaUsuarios;
        private List<string>? _listaEstados;

        #endregion


        #region Propiedades publicas

        [Required(ErrorMessage = "El numero de serie es obligatorio")]
        [StringLength(45, ErrorMessage = "El numero de serie no puede tener más de 45 caracteres")]
        public string? NumeroSerie
        {
            get => _numSerie;
            set => SetProperty(ref _numSerie, value);
        }

        public DateTime FechaAlta
        {
            get => _fechaAlta;
            set => SetProperty(ref _fechaAlta, value);
        }

        [Required(ErrorMessage = "El usuario es obligatorio")]

        public Usuario? UsuarioAlta
        {
            get => _usuarioAlta;
            set => SetProperty(ref _usuarioAlta, value);
        }

        [Required(ErrorMessage = "El árticulo debe tener un modelo")]

        public Modeloarticulo? ModeloArticulos
        {
            get => _modeloArticulo;
            set => SetProperty(ref _modeloArticulo, value);
        }

        public Departamento? Departamento
        {
            get => _departamento;
            set => SetProperty(ref _departamento, value);
        }

        [Required(ErrorMessage = "El espacio es obligatorio")]
        public Espacio Espacio
        {
            get => _espacio;
            set => SetProperty(ref _espacio, value);
        }

        public string Observaciones
        {
            get => _observaciones;
            set => SetProperty(ref _observaciones, value);
        }

        public Articulo? DentroDe
        {
            get => _dentroDe;
            set => SetProperty(ref _dentroDe, value);
        }

        public List<Departamento>? ListaDepartamentos
        {
            get => _listaDepartamentos;
            set => SetProperty(ref _listaDepartamentos, value);
        }

        public List<Espacio>? ListaEspacios
        {
            get => _listaEspacios;
            set => SetProperty(ref _listaEspacios, value);
        }

        public List<Articulo>? ListaArticulos
        {
            get => _listaArticulos;
            set => SetProperty(ref _listaArticulos, value);
        }

        public List<Modeloarticulo>? ListaModelosArticulos
        {
            get => _listaModelosArticulos;
            set => SetProperty(ref _listaModelosArticulos, value);
        }

        public List<Usuario>? ListaUsuarios
        {
            get => _listaUsuarios;
            set => SetProperty(ref _listaUsuarios, value);
        }

        public List<string>? ListaEstados
        {
            get => _listaEstados;
            set => SetProperty(ref _listaEstados, value);
        }


        #endregion


        #region Constructor e Inicializa

        public ArticuloViewModel(ArticuloServicio articuloServicio, DepartamentoServicio departamentoServicio, EspacioServicio espacioServicio, ModeloArticuloServicio modeloArticuloServicio, UsuarioServicio usuarioServicio)
        {
            _articuloServicio = articuloServicio;
            _departamentoServicio = departamentoServicio;
            _espacioServicio = espacioServicio;
            _modeloArticuloServicio = modeloArticuloServicio;
            _usuarioServicio = usuarioServicio;
            _listaEstados = new List<string> { "Operativo", "En reparación", "Obsoleto" };
        }

        public async Task InicializaAsync()
        {
            ListaDepartamentos = await _departamentoServicio.ListAsync();
            ListaEspacios = await _espacioServicio.ListAsync();
            ListaArticulos = await _articuloServicio.ListAsync();
            ListaModelosArticulos = await _modeloArticuloServicio.ListAsync();
            ListaUsuarios = await _usuarioServicio.ListAsync();
            ListaEstados = _listaEstados;

        }

        #endregion


        #region Metodos publicos

        public async Task GuardarAsync()
        {
            //Valida todas las propiedades de la interfaz
            ValidateAll();

            if (!HasErrors)
            {
                Articulo articulo = new Articulo()
                {
                    Numserie = this.NumeroSerie,
                    Fechaalta = this.FechaAlta,
                    Usuarioalta = this.UsuarioAlta?.Idusuario,
                    Modelo = this.ModeloArticulos?.Idmodeloarticulo ?? 0,
                    Departamento = this.Departamento?.Iddepartamento,
                    Espacio = this.Espacio?.Idespacio ?? 0,
                    Observaciones = this.Observaciones,
                    Dentrode = this.DentroDe?.Idarticulo
                };

                //Llama al método Add del servicio para agregar el nuevo modelo
                _articuloServicio.Add(articulo);
                await _articuloServicio.SaveChangesAsync();

            }
            else
            {
                MessageBox.Show("Por favor, corrija los errores antes de guardar.", "Error de validación", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }


        #endregion


        #region Metodos privados

        #endregion
    }
}
