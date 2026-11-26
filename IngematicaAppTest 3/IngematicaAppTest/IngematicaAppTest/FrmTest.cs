using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IngematicaAppTest.Model;
using IngematicaAppTest.Service;

namespace IngematicaAppTest
{
    public partial class FrmTest : Form
    {
        private List<string> historial = new List<string>();

        public FrmTest()
        {
            InitializeComponent();

            InitializeCombos();

            dtpFechaInicial.MinDate = DateTime.Today; //evita seleccionar fechas anteriores a hoy
        }


        private void InitializeCombos()
        {
            InitializeComboTipoTransporte();

            InitializeCoboLocalidad();
        }

        private void InitializeComboTipoTransporte()
        {
            List<TipoTransporteModel> tipoTransporteList = new List<TipoTransporteModel>();
            TipoTransporteService tipoTransporteService = new TipoTransporteService();
            tipoTransporteList = tipoTransporteService.GetList();

            var bindingSourceTipoTransporte = new BindingSource();
            bindingSourceTipoTransporte.DataSource = tipoTransporteList;

            cbTipoTransporte.DataSource = bindingSourceTipoTransporte;
            cbTipoTransporte.DisplayMember = "Nombre";
            cbTipoTransporte.ValueMember = "IdTipoTransporte";
            cbTipoTransporte.SelectedIndex = 0; // Selecciona el primer item por defecto
        }

        private void InitializeCoboLocalidad()
        {
            List<LocalidadModel> localidadList = new List<LocalidadModel>();
            LocalidadService localidadService = new LocalidadService();
            localidadList = localidadService.GetList();

            var bindingSourceLocalidad = new BindingSource();
            bindingSourceLocalidad.DataSource = localidadList;

            cbLocalidadDestino.DataSource = bindingSourceLocalidad;
            cbLocalidadDestino.DisplayMember = "Nombre";
            cbLocalidadDestino.ValueMember = "IdLocalidad";
            cbLocalidadDestino.SelectedIndex = 0;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            DateTime fechaInicial = dtpFechaInicial.Value;

            if (cbLocalidadDestino.SelectedValue == null || cbTipoTransporte.SelectedValue == null)
                return;

            int idLocalidad = (int)cbLocalidadDestino.SelectedValue;

            int idTransporte = (int)cbTipoTransporte.SelectedValue;

            TipoViaje tipoViaje = rbAutopista.Checked ? TipoViaje.Autopista : TipoViaje.Ruta;

            CalculoService cs = new CalculoService();

            decimal totalDias = cs.CalcularTotalDias(idLocalidad, idTransporte, tipoViaje);

            DateTime fechaLlegada = cs.CalcularFechaLlegada(fechaInicial, totalDias);

            txtDiasDemora.Text = totalDias.ToString("0.##");

            txtFechaLlegada.Text = fechaLlegada.ToString("dd/MM/yyyy");

            if (totalDias > 4)
            {
                txtDiasDemora.ForeColor = Color.Red;
                txtFechaLlegada.ForeColor = Color.Red;
            }
            else
            {
                txtDiasDemora.ForeColor = Color.Green;
                txtFechaLlegada.ForeColor = Color.Green;
            }

            // historial
            string tipoViajeStr = rbAutopista.Checked ? "AUTOPISTA" : "RUTA";
            string entradaHistorial = string.Format(
                "{0} → {1}, {2}, {3} → {4} día(s) → {5}",
                fechaInicial.ToString("dd/MM"),
                cbLocalidadDestino.Text,
                cbTipoTransporte.Text,
                tipoViajeStr,
                totalDias.ToString("0.##"),
                fechaLlegada.ToString("dd/MM/yyyy")
            );

            // guarda hasta 20 entradas o elimina la mas antigua
            if (historial.Count >= 20)
            {
                historial.RemoveAt(0);
            }

            historial.Add(entradaHistorial);

            lstHistorial.DataSource = null;      // Desvincula temporalmente
            lstHistorial.DataSource = historial; // Vuelve a vincular para forzar el update
        }

        // no selecciona sabados ni domingos
        private void dtpFechaInicial_ValueChanged(object sender, EventArgs e)
        {
            DateTime fecha = dtpFechaInicial.Value;

            // suma 2 días para moverse hasta el lunes
            if (fecha.DayOfWeek == DayOfWeek.Saturday)
            {
                dtpFechaInicial.Value = fecha.AddDays(2);
            }
            else if (fecha.DayOfWeek == DayOfWeek.Sunday)
            {
                dtpFechaInicial.Value = fecha.AddDays(1);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtDiasDemora.Clear();
            txtFechaLlegada.Clear();
            rbRuta.Checked = true;      

            txtDiasDemora.ForeColor = SystemColors.WindowText;
            txtFechaLlegada.ForeColor = SystemColors.WindowText;
        }
    }
}
