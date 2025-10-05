using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.Utilities;
using System.Collections.ObjectModel;
using System.Globalization;

namespace CreditManager.ViewModels.Credito
{
    public partial class CreditoRecordViewModel : ObservableObject
    {
        private static string tipoPage = "Record";
        private readonly CreditoDA _creditoDA;
        private List<Entities.Credito> CreditosDB = new();

        [ObservableProperty] private ObservableCollection<Entities.Credito> creditos = new();
        [ObservableProperty] private string tituloMes;
        [ObservableProperty] private string tituloSemanaRango;
        [ObservableProperty] private DateTime fechaSeleccionada;
        [ObservableProperty] private decimal totalCobroSemana;
        [ObservableProperty] private decimal totalCapitalEntregado;
        [ObservableProperty] private decimal totalCapitalEntregado_Interes;
        [ObservableProperty] private decimal totalCobrarConInteres;
        [ObservableProperty] private decimal totalPorCobrarConInteres;
        [ObservableProperty] private decimal totalUtilidadCredito;
        [ObservableProperty] private decimal totalCapitalCredito;
        [ObservableProperty] private bool isLoading;

        public class CreditoVM
        {
            public int CreditoID { get; set; }
            public string NombreCompletoCliente { get; set; }
            public decimal Monto { get; set; }
            public decimal MontoACobrar { get; set; }
            public DateTime FechaInicio { get; set; }
            public DateTime FechaFinal { get; set; }
            public string PeriodoPago { get; set; }
            public decimal UtilidadCredito { get; set; }
            public decimal CapitalCredito { get; set; }
            public string Estatus { get; set; }

        }

        [ObservableProperty] private ObservableCollection<CreditoVM> creditosVM = new();

        public CreditoRecordViewModel(CreditoDA creditoDA)
        {
            _creditoDA = creditoDA;
            FechaSeleccionada = DateTime.Now;
            IsLoading = true;   
            CalcularTitulo();
            IsLoading = false;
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

                var vm = new CreditoVM
                {
                    CreditoID = cds.CreditoID,
                    NombreCompletoCliente = cds.NombreCompletoCliente,
                    Monto = cds.Monto,
                    MontoACobrar = cds.MontoACobrar,
                    FechaInicio = cds.FechaInicio,
                    FechaFinal = cds.FechaFinal,
                    PeriodoPago = cds.PeriodoPago,
                    UtilidadCredito = cds.UtilidadCredito,
                    CapitalCredito = cds.CapitalCredito,
                    Estatus = cds.Estatus,
                };

                CreditosVM.Add(vm);

            }
        }

        private void CalcularTitulo()
        {
            TituloMes = $"LISTA DE CRÉDITOS EN EL MES DE {FechaSeleccionada: MMMM 'DEL' yyyy}".ToUpper();
        }

        [RelayCommand]
        private void IrAHoy()
        {
            FechaSeleccionada = DateTime.Now;
            CalcularTitulo();
            CargarCreditosAsync();
        }

        [RelayCommand]
        private void MesAnterior()
        {
            FechaSeleccionada = FechaSeleccionada.AddMonths(-1);
            CalcularTitulo();
            CargarCreditosAsync();
        }

        [RelayCommand]
        private void MesSiguiente()
        {
            FechaSeleccionada = FechaSeleccionada.AddMonths(1); ;
            CalcularTitulo();
            CargarCreditosAsync();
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
