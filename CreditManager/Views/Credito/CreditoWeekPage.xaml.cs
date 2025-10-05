using CreditManager.ViewModels;
using CreditManager.ViewModels.Credito;

namespace CreditManager.Views.Credito
{
    public partial class CreditoWeekPage : ContentPage
    {
        private readonly CreditoWeekViewModel _vm;

        public CreditoWeekPage(CreditoWeekViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.CargarCreditosAsync();
        }
    }
}
