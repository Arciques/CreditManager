using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.Utilities;
using CreditManager.Views.Pago;
using System.Collections.ObjectModel;
using System.Globalization;

namespace CreditManager.ViewModels.Credito
{
    public partial class CreditoCurrentViewModel : ObservableObject
    {
        private static string tipoPage = "Current";

        private readonly CreditoDA _creditoDA;
        private readonly PagoDA _pagoDA;

        private List<Entities.Credito> CreditosDB = new();

        [ObservableProperty] private string tituloSemana;
        [ObservableProperty] private string tituloSemanaRango;
        [ObservableProperty] private DateTime fechaSeleccionada;
        [ObservableProperty] private decimal totalCobroSemana;
        [ObservableProperty] private decimal totalCapitalEntregado;
        [ObservableProperty] private decimal totalCapitalEntregado_Interes;
        [ObservableProperty] private decimal totalCobrarConInteres;
        [ObservableProperty] private decimal totalPorCobrarConInteres;
        [ObservableProperty] private decimal totalUtilidadCredito;
        [ObservableProperty] private decimal totalCapitalCredito;

        public class CreditoVM
        {
            public int CreditoID { get; set; }
            public string NombreCompletoCliente { get; set; }
            public decimal Monto { get; set; }
            public decimal MontoACobrar { get; set; }
            public DateTime FechaInicio { get; set; }
            public DateTime FechaFinal { get; set; }
            public int PagosFaltantes { get; set; }
            public string PeriodoPago { get; set; }
            public decimal PorCobrar { get; set; }
            public decimal UtilidadCredito { get; set; }
            public decimal CapitalCredito { get; set; }

        }


        [ObservableProperty] private ObservableCollection<CreditoVM> creditosVM = new();

        public CreditoCurrentViewModel(CreditoDA creditoDA, PagoDA pagoDA)
        {
            _creditoDA = creditoDA;
            _pagoDA = pagoDA;
            FechaSeleccionada = DateTime.Now;
            CalcularTitulo();
        }

        [RelayCommand]
        public async Task CargarCreditosAsync()
        {
            InitializeTotals();
            CreditosDB = await _creditoDA.GetCredito(tipoPage, FechaSeleccionada);
            CreditosVM.Clear();

            foreach (var cds in CreditosDB)
            {
                TotalCobroSemana = TotalCobroSemana + cds.PagoDeLaSemana;

                TotalCapitalEntregado = TotalCapitalEntregado + cds.Monto;
                TotalCapitalEntregado_Interes = TotalCapitalEntregado_Interes + cds.MontoACobrar;
                TotalPorCobrarConInteres = TotalPorCobrarConInteres + cds.PorCobrar;
                TotalUtilidadCredito = TotalUtilidadCredito + cds.UtilidadCredito;
                TotalCapitalCredito = TotalCapitalCredito + cds.CapitalCredito;

                CreditoVM vm = new CreditoVM
                {
                    CreditoID = cds.CreditoID,
                    NombreCompletoCliente = cds.NombreCompletoCliente,
                    Monto = cds.Monto,
                    MontoACobrar = cds.MontoACobrar,
                    FechaInicio = cds.FechaInicio,
                    FechaFinal = cds.FechaFinal,
                    PagosFaltantes = cds.PagosFaltantes,
                    PeriodoPago = cds.PeriodoPago,
                    PorCobrar = cds.PorCobrar,
                    UtilidadCredito = cds.UtilidadCredito,
                    CapitalCredito = cds.CapitalCredito,
                };

                CreditosVM.Add(vm);
            }
        }

        private void CalcularTitulo()
        {
            var culture = CultureInfo.CurrentCulture;
            var calendar = culture.Calendar;

            // inicio y fin de la semana
            var inicioSemana = FechaSeleccionada.StartOfWeek(DayOfWeek.Monday);
            var finSemana = inicioSemana.AddDays(6);

            int semana = calendar.GetWeekOfYear(
                FechaSeleccionada,
                culture.DateTimeFormat.CalendarWeekRule,
                culture.DateTimeFormat.FirstDayOfWeek);

            int totalSemanas = ISOWeek.GetWeeksInYear(FechaSeleccionada.Year);

            TituloSemana = $"SEMANA {semana} de {totalSemanas} DEL {FechaSeleccionada:yyyy} - LISTA DE CRÉDITOS AL {FechaSeleccionada:dd 'DE' MMMM 'DEL' yyyy}".ToUpper();
            TituloSemanaRango = $"DEL {inicioSemana:dd 'DE' MMMM} AL {finSemana:dd 'DE' MMMM DEL yyyy}".ToUpper();

        }

        [RelayCommand]
        private void IrAHoy()
        {
            FechaSeleccionada = DateTime.Now;
            CalcularTitulo();
            CargarCreditosAsync();
        }

        [RelayCommand]
        private void SemanaAnterior()
        {
            FechaSeleccionada = FechaSeleccionada.AddDays(-7);
            CalcularTitulo();
            CargarCreditosAsync();
        }

        [RelayCommand]
        private void SemanaSiguiente()
        {
            FechaSeleccionada = FechaSeleccionada.AddDays(7);
            CalcularTitulo();
            CargarCreditosAsync();
        }

        [RelayCommand]
        private async Task RegistrarPagosAsync(CreditoVM credito)
        {
            var inicioSemana = FechaSeleccionada.StartOfWeek(DayOfWeek.Monday);
            var finSemana = inicioSemana.AddDays(6);

            //List<Entities.Pago> pagoSemana = _db.Pagos.Where(p => p.CreditoID == credito.CreditoID).ToList();
            List<Entities.Pago> pagoSemana = _pagoDA.GetPagoByCreditoID(credito.CreditoID);

            if (pagoSemana == null) return;

            PagoPaymentPage popup = new PagoPaymentPage(_pagoDA, this, pagoSemana);
            await App.Current.MainPage.ShowPopupAsync(popup);
            await CargarCreditosAsync();
        }

        private void InitializeTotals()
        {
            TotalCobroSemana = 0;
            TotalCapitalEntregado = 0;
            TotalCapitalEntregado_Interes = 0;
            TotalPorCobrarConInteres = 0;
            TotalUtilidadCredito = 0;
            TotalCapitalCredito = 0;
        }

    }
}
