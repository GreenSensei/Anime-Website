using Data_Access_Layer;
using Kiroku_Desktop.UserControls;
using Logic_Layer_Service;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace Kiroku_Desktop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Set application configuration before DI setup
            ApplicationConfiguration.Initialize();

            // Define the connection string directly
            var connectionString = "Server=mssqlstud.fhict.local;Database=dbi526769;User Id=dbi526769;Password=Kab4gDrXFM;TrustServerCertificate=True;";

            // Configure dependency injection
            var services = new ServiceCollection();
            services.AddScoped<IAnimeRepository>(provider => new AnimeRepository(connectionString));
            services.AddScoped<AnimeService>();

            // Register User Controls
            services.AddTransient<UC_AddAnime>();
            services.AddTransient<UC_EditAnime>();

            // Register the Main Form
            services.AddSingleton<Main>();

            var serviceProvider = services.BuildServiceProvider();

            // Run the main form after building the service provider
            var mainForm = serviceProvider.GetRequiredService<Main>();
            Application.Run(mainForm);
        }
    }
}
