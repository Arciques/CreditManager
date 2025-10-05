using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.Entities;
using CreditManager.ViewModels.Credito;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditManager.ViewModels.Pago
{
    public partial class PagoPayViewModel : ObservableObject
    {
        private readonly PagoDA _pagoDA;
        private readonly CreditoWeekViewModel _parentVm;
        private readonly Entities.Pago _pago;
        PagoVM pagoVM = new PagoVM();

        public PagoPayViewModel(PagoDA pagoDA, CreditoWeekViewModel parentVm, Entities.Pago pago)
        {
            _pagoDA = pagoDA;
            _parentVm = parentVm;
            _pago = pago;
            
            pagoVM = new PagoVM()
            {
                PagoID = pago.PagoID,
                CreditoID = pago.CreditoID,
                FechaCompromiso = pago.FechaCompromiso,
                FechaPago = pago.FechaPago,
                Monto = pago.Monto,
                NumCuota = pago.NumCuota,
                Estatus = pago.Estatus
            };

            CreditoID = pagoVM.CreditoID;
            FechaCompromiso = pagoVM.FechaCompromiso;
            FechaPago = pagoVM.FechaPago;
            Monto = pagoVM.Monto;
            NumCuota = pagoVM.NumCuota;
            Estatus = pagoVM.Estatus;
        }

        [ObservableProperty] private int creditoID;
        [ObservableProperty] private DateTime fechaCompromiso;
        [ObservableProperty] private DateTime fechaPago;
        [ObservableProperty] private decimal monto;
        [ObservableProperty] private int numCuota;
        [ObservableProperty] private string estatus;

        public class PagoVM
        {
            public int PagoID { get; set; }
            public int CreditoID { get; set; }
            public DateTime FechaCompromiso { get; set; }
            public DateTime FechaPago { get; set; }
            public decimal Monto { get; set; }
            public int NumCuota { get; set; }
            public string Estatus { get; set; }
        }

        public event Action PagoRegistrado;

        [RelayCommand]
        public async Task RegistrarPagoAsync()
        {
            await _pagoDA.SavePago(pagoVM.PagoID, pagoVM.CreditoID, pagoVM.FechaPago);
            PagoRegistrado?.Invoke();
        }

    }
}
