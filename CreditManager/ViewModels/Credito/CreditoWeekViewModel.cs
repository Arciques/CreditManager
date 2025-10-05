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
    public partial class CreditoWeekViewModel : ObservableObject
    {
        private static string tipoPage = "Week";

        private readonly CreditoDA _creditoDA;
        private readonly PagoDA _pagoDA;
        private List<Entities.Credito> CreditosDB = new();

        [ObservableProperty] private string tituloSemana;
        [ObservableProperty] private string tituloSemanaRango;
        [ObservableProperty] private DateTime fechaSeleccionada;
        [ObservableProperty] private decimal totalCobroSemana;
        [ObservableProperty] private decimal totalCobradoSemana;
        [ObservableProperty] private decimal totalCapitalEntregado;
        [ObservableProperty] private decimal totalCapitalEntregado_Interes;
        [ObservableProperty] private decimal totalCobrarConInteres;
        [ObservableProperty] private string estatusPagoSemanal;

        public class CreditoVM
        {
            public int CreditoID { get; set; }
            public string NombreCompletoCliente { get; set; }
            public decimal Monto { get; set; }
            public decimal MontoACobrar { get; set; }
            public decimal PagoDeLaSemana { get; set; }
            public DateTime FechaCompromiso { get; set; }
            public decimal PorCobrar { get; set; }
            public string PeriodoPago { get; set; }
            public string EstatusSemanaActual { get; set; }

        }

        [ObservableProperty] private ObservableCollection<CreditoVM> creditosVM = new();


        public CreditoWeekViewModel(CreditoDA creditoDA, PagoDA pagoDA)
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

            DateTime inicioSemana = FechaSeleccionada.StartOfWeek(DayOfWeek.Monday);
            DateTime finSemana = inicioSemana.AddDays(6);

            CreditosDB = await _creditoDA.GetCredito(tipoPage, FechaSeleccionada);

            CreditosVM.Clear();

            foreach (var cds in CreditosDB)
            {
                TotalCapitalEntregado = TotalCapitalEntregado + cds.Monto;
                TotalCapitalEntregado_Interes = TotalCapitalEntregado_Interes + cds.MontoACobrar;

                var pagoSemana = cds.Pagos.FirstOrDefault(p => p.FechaCompromiso >= inicioSemana && p.FechaCompromiso <= finSemana);
                string estatusSemanaActual = pagoSemana != null ? pagoSemana.Estatus : "Sin pago esta semana";
                DateTime fechaCompromiso = pagoSemana.FechaCompromiso;

                if (estatusSemanaActual == "Pendiente")
                {
                    TotalCobroSemana = TotalCobroSemana + cds.PagoDeLaSemana;
                }
                else
                {
                    TotalCobradoSemana = TotalCobradoSemana + cds.PagoDeLaSemana;
                }

                var vm = new CreditoVM
                {
                    CreditoID = cds.CreditoID,
                    NombreCompletoCliente = cds.NombreCompletoCliente,
                    Monto = cds.Monto,
                    MontoACobrar = cds.MontoACobrar,
                    PagoDeLaSemana = cds.PagoDeLaSemana,
                    FechaCompromiso = fechaCompromiso,
                    PorCobrar = cds.PorCobrar,
                    PeriodoPago = cds.PeriodoPago,
                    EstatusSemanaActual = estatusSemanaActual,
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
        private async Task IrAHoy()
        {
            FechaSeleccionada = DateTime.Now;
            CalcularTitulo();
            await CargarCreditosAsync();
        }

        [RelayCommand]
        private async Task SemanaAnterior()
        {
            FechaSeleccionada = FechaSeleccionada.AddDays(-7);
            CalcularTitulo();
            await CargarCreditosAsync();
        }

        [RelayCommand]
        private async Task SemanaSiguiente()
        {
            FechaSeleccionada = FechaSeleccionada.AddDays(7);
            CalcularTitulo();
            await CargarCreditosAsync();
        }

        [RelayCommand]
        private async Task RegistrarPagoAsync(CreditoVM credito)
        {
            var inicioSemana = FechaSeleccionada.StartOfWeek(DayOfWeek.Monday);
            var finSemana = inicioSemana.AddDays(6);

            //Entities.Pago pagoSemana = _db.Pagos.Where(p => p.CreditoID == credito.CreditoID && p.FechaCompromiso >= inicioSemana && p.FechaCompromiso <= finSemana).FirstOrDefault();
            Entities.Pago pagoSemana = _pagoDA.GetPagoByWeek(credito.CreditoID, inicioSemana, finSemana);

            if (pagoSemana == null) return;

            var popup = new PagoPayPage(_pagoDA, this, pagoSemana);
            await App.Current.MainPage.ShowPopupAsync(popup);
            await CargarCreditosAsync();
        }

        private void InitializeTotals()
        {
            TotalCobroSemana = 0;
            TotalCobradoSemana = 0;
            TotalCapitalEntregado = 0;
            TotalCapitalEntregado_Interes = 0;
        }

    }
}
