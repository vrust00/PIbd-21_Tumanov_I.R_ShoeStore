using Unity;
using Unity.Lifetime;
//using ShoeStore.Repositories;
//using ShoeStore.Repositories.Implementations;
using ShoeStore.Forms;

namespace ShoeStore
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // Запрашиваем у контейнера главную форму, он сам подтянет все нужные зависимости
            Application.Run(CreateContainer().Resolve<FormMain>());
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();

            // Регистрация справочников
            container.RegisterType<IManufacturerRepository, ManufacturerRepository>(new TransientLifetimeManager());
            container.RegisterType<IShoeRepository, ShoeRepository>(new TransientLifetimeManager());
            container.RegisterType<IEmployeeRepository, EmployeeRepository>(new TransientLifetimeManager());

            // Регистрация операций
            container.RegisterType<IShoeArrivalRepository, ShoeArrivalRepository>(new TransientLifetimeManager());
            container.RegisterType<IShoeSaleRepository, ShoeSaleRepository>(new TransientLifetimeManager());

            return container;
        }
    }
}