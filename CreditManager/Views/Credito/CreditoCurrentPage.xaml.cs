using CreditManager.ViewModels.Credito;


namespace CreditManager.Views.Credito
{
    public partial class CreditoCurrentPage : ContentPage
    {
        private readonly CreditoCurrentViewModel _vm;
        public CreditoCurrentPage(CreditoCurrentViewModel vm)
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