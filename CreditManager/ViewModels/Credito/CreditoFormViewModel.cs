using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.Entities;
using CreditManager.Utilities;
using CreditManager.Views.Credito;
using System.Collections.ObjectModel;

namespace CreditManager.ViewModels.Credito
{
    public partial class CreditoFormViewModel : ObservableObject
    {
        private readonly CreditoDA _creditoDA;
        private readonly ClienteDA _clienteDA;
        private readonly UserSession _session;

        [ObservableProperty] private ObservableCollection<Cliente> clientes = new();
        [ObservableProperty] private List<int> plazos = new();
        [ObservableProperty] private List<string> periodoPagos = new() { "Semanal", "Quincenal", "Mensual" };
        [ObservableProperty] private Cliente clienteSeleccionado;
        [ObservableProperty] private decimal montoCredito;
        [ObservableProperty] private decimal interesCredito;
        [ObservableProperty] private int plazoSeleccionado;
        [ObservableProperty] private string periodoSeleccionado;
        [ObservableProperty] private DateTime fechaInicio = DateTime.Today;
        [ObservableProperty] private DateTime fechaFinal = DateTime.Today;
        [ObservableProperty] private decimal montoCredito_calc;
        [ObservableProperty] private decimal montoCredito_Interes_calc;
        [ObservableProperty] private int cantidadPagos_calc;
        [ObservableProperty] private decimal pagoPeriodo_calc;
        [ObservableProperty] private List<DateTime> fechasPagos = new();
        [ObservableProperty] private ObservableCollection<FechasPago> pagosSimulados = new();

        public CreditoFormViewModel(CreditoDA creditoDA, ClienteDA clienteDA, UserSession session)
        {
            _creditoDA = creditoDA;
            _clienteDA = clienteDA;
            _session = session;
            CargarClientes();

        }

        public void CargarClientes()
        {
            ResetFormulario();

            List<Cliente> clientes = _clienteDA.GetClientesActivos();

            Clientes.Clear();
            foreach (Cliente cliente in clientes)
            {
                Clientes.Add(cliente);
            }

            Plazos = Enumerable.Range(4, 9).ToList();

        }

        [RelayCommand]
        public async Task CotizarCredito()
        {
            if (!ValidarFormulario(out var error))
            {
                await Application.Current.MainPage.DisplayAlert("Error", error, "OK");
                return;
            }

            //Monto Otorgado
            MontoCredito_calc = MontoCredito;

            // Monto con Interes Calculado
            decimal interesMensual = MontoCredito * (InteresCredito / 100);
            decimal interesTotal = interesMensual * PlazoSeleccionado;
            MontoCredito_Interes_calc = MontoCredito + interesTotal;

            //Cantidad de Pagos
            switch (PeriodoSeleccionado)
            {
                case "Semanal":
                    CantidadPagos_calc = PlazoSeleccionado * 4;
                    break;
                case "Quincenal":
                    CantidadPagos_calc = PlazoSeleccionado * 2;
                    break;
                case "Mensual":
                    CantidadPagos_calc = PlazoSeleccionado;
                    break;
            }

            //Pago por Periodo
            PagoPeriodo_calc = MontoCredito_Interes_calc / CantidadPagos_calc;

            //Simulacion de los pagos

            PagosSimulados.Clear();

            switch (PeriodoSeleccionado)
            {
                case "Semanal":
                    for (int i = 0; i < CantidadPagos_calc; i++)
                    {
                        PagosSimulados.Add(new FechasPago
                        {
                            NumeroPago = i + 1,
                            FechaPago = FechaInicio.AddDays(7 * i),
                            MontoPago = PagoPeriodo_calc
                        });
                    }
                    break;

                case "Quincenal":
                    for (int i = 0; i < CantidadPagos_calc; i++)
                    {
                        PagosSimulados.Add(new FechasPago
                        {
                            NumeroPago = i + 1,
                            FechaPago = FechaInicio.AddDays(15 * i),
                            MontoPago = PagoPeriodo_calc
                        });
                    }
                    break;

                case "Mensual":
                    for (int i = 0; i < CantidadPagos_calc; i++)
                    {
                        PagosSimulados.Add(new FechasPago
                        {
                            NumeroPago = i + 1,
                            FechaPago = FechaInicio.AddMonths(i),
                            MontoPago = PagoPeriodo_calc
                        });
                    }
                    break;
            }

            FechaFinal = PagosSimulados.Last().FechaPago;

        }

        [RelayCommand]
        public async Task CrearCredito()
        {
            if (!ValidarFormulario(out var error))
            {
                await Application.Current.MainPage.DisplayAlert("Error!", error, "OK");
                return;
            }

            if (!(await Application.Current.MainPage.DisplayAlert("Alerta!", "¿Esta seguro de que quieres crear el Credito?", "Si", "Cancelar", FlowDirection.LeftToRight)))
            {
                return;
            }

            await CotizarCredito();

            Entities.Credito credito = new Entities.Credito
            {
                ClienteID = ClienteSeleccionado.ClienteID,
                Monto = MontoCredito,
                Plazos = PlazoSeleccionado,
                PeriodoPago = PeriodoSeleccionado,
                Interes = InteresCredito,
            };
            
            await _creditoDA.SaveCredito(_session, credito, PagosSimulados.ToList());

            if (Application.Current.MainPage is AppShell shell)
                await shell.GoToAsync("///CreditoRecordPage");
        }      

        private bool ValidarFormulario(out string mensajeError)
        {
            if (ClienteSeleccionado == null) { mensajeError = "Debe seleccionar un cliente."; return false; }
            if (MontoCredito <= 0) { mensajeError = "Debe ingresar un monto válido."; return false; }
            if (InteresCredito <= 0) { mensajeError = "Debe ingresar un interés válido."; return false; }
            if (PlazoSeleccionado <= 0) { mensajeError = "Debe seleccionar un plazo."; return false; }
            if (string.IsNullOrEmpty(PeriodoSeleccionado)) { mensajeError = "Debe seleccionar un período de pago."; return false; }
            if (FechaInicio == default) { mensajeError = "Debe seleccionar una fecha de inicio."; return false; }
            mensajeError = string.Empty;
            return true;
        }

        public void ResetFormulario()
        {
            ClienteSeleccionado = null;
            MontoCredito = 0;
            InteresCredito = 0;
            PlazoSeleccionado = 0;
            PeriodoSeleccionado = null;
            FechaInicio = DateTime.Today;

            MontoCredito_calc = 0;
            MontoCredito_Interes_calc = 0;
            CantidadPagos_calc = 0;
            PagoPeriodo_calc = 0;

            PagosSimulados.Clear();
        }
    }
}
