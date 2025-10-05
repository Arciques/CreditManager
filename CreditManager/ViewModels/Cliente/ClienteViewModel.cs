using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.Entities;
using CreditManager.Views;
using CreditManager.Views.Cliente;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace CreditManager.ViewModels
{
    public partial class ClienteViewModel : ObservableObject
    {
        private readonly ClienteDA _clienteDA;

        [ObservableProperty] private ObservableCollection<Cliente> clientes = new();
        [ObservableProperty] private string filtro;
        [ObservableProperty] private bool isLoading;

        public ClienteViewModel(ClienteDA clienteDA)
        {
            _clienteDA = clienteDA;
        }

        [RelayCommand]
        public async Task CargarClientesAsync()
        {
            try
            {
                IsLoading = true;
                await Task.Delay(50);

                Clientes = new ObservableCollection<Cliente>(
                    await _clienteDA.GetClientes(Filtro)
                );
            }
            finally
            {
                IsLoading = false;
            }
        }

        partial void OnFiltroChanged(string value)
        {
            _ = CargarClientesAsync();
        }

        [RelayCommand]
        private async Task NuevoClienteAsync()
        {
            var popup = new ClienteFormPage(_clienteDA, this);
            await App.Current.MainPage.ShowPopupAsync(popup);
        }

        [RelayCommand]
        private async Task VerDetallesAsync(Cliente cliente)
        {
            if (cliente == null) return;

            var popup = new ClienteDetailsPage(cliente);
            await App.Current.MainPage.ShowPopupAsync(popup);
        }

        [RelayCommand]
        private async Task EditarClienteAsync(Cliente cliente)
        {
            if (cliente == null) return;

            var popup = new ClienteEditPage(_clienteDA, this, cliente);
            await App.Current.MainPage.ShowPopupAsync(popup);
        }
    }
}
