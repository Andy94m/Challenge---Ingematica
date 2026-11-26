using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IngematicaAppTest.Model;

namespace IngematicaAppTest.Business
{
    public partial class CalculoBusiness
    {
        public decimal CalcularTotalDias(int idLocalidad, int idTipoTransporte, TipoViaje tipoViaje)
        {
            LocalidadBusiness lb = new LocalidadBusiness();

            TipoTransporteBusiness tb = new TipoTransporteBusiness();

            LocalidadModel localidad = lb.GetById(idLocalidad);

            TipoTransporteModel transporte = tb.GetById(idTipoTransporte);

            decimal coefViaje = (tipoViaje == TipoViaje.Autopista) ? 1.1m : 1.0m;

            decimal total = localidad.DiasDemora * transporte.CoeficineteDemora * coefViaje;

            return total;
        }

        public DateTime CalcularFechaLlegada(DateTime fechaInicial, decimal totalDias)
        {
            int diasEnteros = (int)Math.Ceiling(totalDias);

            DateTime fechaLlegada = fechaInicial.AddDays(diasEnteros);

            if (fechaLlegada.DayOfWeek == DayOfWeek.Saturday)
            {
                fechaLlegada = fechaLlegada.AddDays(2);
            }
            else if (fechaLlegada.DayOfWeek == DayOfWeek.Sunday)
            {
                fechaLlegada = fechaLlegada.AddDays(1);
            }

            return fechaLlegada;
        }
    }
}
