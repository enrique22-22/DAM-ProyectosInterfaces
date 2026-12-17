using di.proyecto.clase._2026.Datos.Repositorios;
using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios.Interfaces;

namespace di.proyecto.clase._2026.Servicios
{
    public class ArticuloServicio
        : ServicioGenerico<Articulo>, IArticuloServicio
    {
        private readonly IArticuloRepositorio _articuloRepositorio;
        private readonly IModeloArticuloRepositorio _modeloArticuloRepositorio;
        private readonly IGenericRepository<Departamento> _departamentoRepositorio;
        private readonly IGenericRepository<Espacio> _espacioRepositorio;

        public ArticuloServicio(
            IArticuloRepositorio articuloRepositorio,
            IModeloArticuloRepositorio modeloArticuloRepositorio,
            IGenericRepository<Departamento> departamentoRepositorio,
            IGenericRepository<Espacio> espacioRepositorio)
            : base(articuloRepositorio)
        {
            _articuloRepositorio = articuloRepositorio
                ?? throw new ArgumentNullException(nameof(articuloRepositorio));
            _modeloArticuloRepositorio = modeloArticuloRepositorio
                ?? throw new ArgumentNullException(nameof(modeloArticuloRepositorio));
            _departamentoRepositorio = departamentoRepositorio
                ?? throw new ArgumentNullException(nameof(departamentoRepositorio));
            _espacioRepositorio = espacioRepositorio
                ?? throw new ArgumentNullException(nameof(espacioRepositorio));
        }

        public Task<List<Modeloarticulo>> ObtenerModelosAsync(
            CancellationToken cancellationToken = default)
        {
            return _modeloArticuloRepositorio.ListAsync(
                cancellationToken: cancellationToken);
        }

        public Task<List<Articulo>> ObtenerArticulosAsync(
            CancellationToken cancellationToken = default)
        {
            return _articuloRepositorio.ListAsync(
                cancellationToken: cancellationToken);
        }

        public Task<List<Departamento>> ObtenerDepartamentosAsync(
            CancellationToken cancellationToken = default)
        {
            return _departamentoRepositorio.ListAsync(
                cancellationToken: cancellationToken);
        }

        public Task<List<Espacio>> ObtenerEspaciosAsync(
            CancellationToken cancellationToken = default)
        {
            return _espacioRepositorio.ListAsync(
                cancellationToken: cancellationToken);
        }

        public async Task<Articulo> CrearArticuloAsync(Articulo articulo, CancellationToken cancellationToken = default)
        {
            // Comprueba que el artículo no venga nulo
            ArgumentNullException.ThrowIfNull(articulo);

            // Obtiene todos los artículos guardados en la base de datos
            List<Articulo> articulos = await ObtenerArticulosAsync(cancellationToken);

            // Si hay artículos, busca el ID más alto; si no, se queda en 0
            int ultimoId = 0;
            if (articulos.Count > 0)
            {
                ultimoId = articulos.Max(a => a.Idarticulo);
            }

            // Asigna el siguiente ID sumando 1 al último
            articulo.Idarticulo = ultimoId + 1;

            // Añade el artículo y guarda los cambios en la base de datos
            Add(articulo);
            await SaveChangesAsync(cancellationToken);

            // Devuelve el artículo creado con su nuevo ID
            return articulo;
        }
    }
}