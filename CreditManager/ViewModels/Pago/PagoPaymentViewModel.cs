using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.ViewModels.Credito;
using System.Collections.ObjectModel;

namespace CreditManager.ViewModels.Pago
{
    public partial class PagoPaymentViewModel : ObservableObject
    {
        private readonly PagoDA _pagoDA;
        private readonly CreditoCurrentViewModel _parentVm;
        private readonly List<Entities.Pago> _pagos;


        public PagoPaymentViewModel(PagoDA pagoDA, CreditoCurrentViewModel parentVm, List<Entities.Pago> pagos)
        {
            _pagoDA = pagoDA;
            _parentVm = parentVm;
            _pagos = pagos;

            //CreditoID = pagos.FirstOrDefault().CreditoID;

            foreach (var p in _pagos)
            {
                PagoVM pagoVM = new PagoVM()
                {
                    PagoID = p.PagoID,
                    CreditoID = p.CreditoID,
                    FechaCompromiso = p.FechaCompromiso,
                    FechaPago = p.FechaPago,
                    Monto = p.Monto,
                    NumCuota = p.NumCuota,
                    Estatus = p.Estatus == "Pagado" ? true : false,
                };

                PagosVM.Add(pagoVM);
            }

            CreditoID = PagosVM.Count();

        }

        [ObservableProperty] private int creditoID;
        [ObservableProperty] private ObservableCollection<PagoVM> pagosVM = new();

        public class PagoVM
        {
            public int PagoID { get; set; }
            public int CreditoID { get; set; }
            public DateTime FechaCompromiso { get; set; }
            public DateTime FechaPago { get; set; }
            public decimal Monto { get; set; }
            public int NumCuota { get; set; }
            public bool Estatus { get; set; }
        }

        public event Action PagosRegistrado;

        [RelayCommand]
        public async Task RegistrarPagosAsync()
        {
            foreach (var pagoVM in PagosVM)
            {
                await _pagoDA.SavePagos(pagoVM.PagoID, pagoVM.CreditoID, pagoVM.FechaPago, pagoVM.Estatus);
            }
            PagosRegistrado?.Invoke();
        }
    }
}
