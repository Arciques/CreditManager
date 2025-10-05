using CommunityToolkit.Maui;
using CreditManager.DataAccess;
using CreditManager.Entities;
using CreditManager.Utilities;
using CreditManager.ViewModels;
using CreditManager.ViewModels.Configuracion;
using CreditManager.ViewModels.Credito;
using CreditManager.Views;
using CreditManager.Views.Configuracion;
using CreditManager.Views.Credito;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CreditManager
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()                
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
                });

            string dbPath = ConexionDB.DevolverRuta("CreditManagerDB.db");
            builder.Services.AddDbContext<CreditDbContext>(options => options.UseSqlite($"Filename={dbPath}"));
            
            //ViewModels            
            builder.Services.AddTransient<CreditoRecordViewModel>();
            builder.Services.AddTransient<CreditoCurrentViewModel>();
            builder.Services.AddTransient<CreditoWeekViewModel>();
            builder.Services.AddSingleton<CreditoFormViewModel>();
            builder.Services.AddTransient<ClienteViewModel>();            
            builder.Services.AddTransient<DataManagementViewModel>();            

            //DataAccess
            builder.Services.AddTransient<CreditoDA>();
            builder.Services.AddTransient<ClienteDA>();
            builder.Services.AddTransient<PagoDA>();
            builder.Services.AddTransient<UsuarioDA>();

            //Pages
            builder.Services.AddTransient<CreditoRecordPage>();
            builder.Services.AddTransient<CreditoCurrentPage>();
            builder.Services.AddTransient<CreditoWeekPage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<DataManagementPage>();


            builder.Services.AddSingleton<CreditoDA>();
            builder.Services.AddSingleton<UserSession>();


            using (var scope = builder.Services.BuildServiceProvider().CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<CreditDbContext>();
                db.Database.EnsureCreated();

                if (!db.Usuarios.Any(u => u.Username == "Admin"))
                {
                    db.Usuarios.Add(new Usuario
                    {
                        Username = "Admin",
                        Password = "Admin123",
                        NombreCompleto = "Administrador",
                        Tipo = "Administrador",
                        Activo = true
                    });

                    db.Usuarios.Add(new Usuario
                    {
                        Username = "Arejon",
                        Password = "Arejon123",
                        NombreCompleto = "Andres Rejon",
                        Tipo = "Gerente",
                        Activo = true
                    });

                    db.SaveChanges();
                }
            }

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
