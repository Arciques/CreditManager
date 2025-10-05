
using CommunityToolkit.Maui.Extensions;
using CreditManager.ViewModels;

namespace CreditManager.Views.Cliente
{
    public partial class ClientePage : ContentPage
    {
        private readonly ClienteViewModel _vm;

        public ClientePage(ClienteViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is ClienteViewModel vm)
            {
                await vm.CargarClientesAsync();
            }
        }        
    }
}