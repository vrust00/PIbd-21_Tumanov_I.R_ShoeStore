using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using ShoeStore.Forms;
using ShoeStore.Repositories;
using ShoeStore.Repositories.Implementations;
using Unity;
using Unity.Lifetime;

namespace ShoeStore
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(config)
                .CreateLogger();

            try
            {
                ApplicationConfiguration.Initialize();
                Application.Run(CreateContainer().Resolve<FormMain>());
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();
            container.AddExtension(new Diagnostic());
            var loggerFactory = LoggerFactory.Create(builder => builder.AddSerilog(Log.Logger));
            container.RegisterInstance(loggerFactory);
            container.RegisterType(typeof(ILogger<>), typeof(Logger<>), new TransientLifetimeManager());

            container.RegisterType<DataContext>(new TransientLifetimeManager());

            container.RegisterType<IManufacturerRepository, ManufacturerRepository>(new TransientLifetimeManager());
            container.RegisterType<IShoeRepository, ShoeRepository>(new TransientLifetimeManager());
            container.RegisterType<IEmployeeRepository, EmployeeRepository>(new TransientLifetimeManager());

            container.RegisterType<IShoeArrivalRepository, ShoeArrivalRepository>(new TransientLifetimeManager());
            container.RegisterType<IShoeSaleRepository, ShoeSaleRepository>(new TransientLifetimeManager());

            return container;
        }
    }
}
