using di.proyecto.clase._2026.Datos.Repositorios;
using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace di.proyecto.clase._2026.Servicios
{
    public class DepartamentoServicio : ServicioGenerico<Departamento>, IDepartamentoServicio
    {
        public DepartamentoServicio(IGenericRepository<Departamento> repositorio) : base(repositorio)
        {
        }
    }
}
