using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IngematicaAppTest.Business;
using IngematicaAppTest.Model;

namespace IngematicaAppTest.Service
{
    public partial class CalculoService
    {
        public decimal CalcularTotalDias(int idLocalidad, int idTipoTransporte, TipoViaje tipoViaje)
        {
            CalculoBusiness cb = new CalculoBusiness();

            return cb.CalcularTotalDias(idLocalidad, idTipoTransporte, tipoViaje);
        }

        public DateTime CalcularFechaLlegada(DateTime fechaInicial, decimal totalDias)
        {
            CalculoBusiness cb = new CalculoBusiness();

            return cb.CalcularFechaLlegada(fechaInicial, totalDias);
        }
    }
}
