using ShoeStore.Entities;
using ShoeStore.Repositories;

namespace ShoeStore.Repositories.Implementations
{
    internal class ManufacturerRepository : IManufacturerRepository
    {
        public void CreateManufacturer(Manufacturer manufacturer) { }
        public void DeleteManufacturer(int id) { }
        public void UpdateManufacturer(Manufacturer manufacturer) { }
        public IEnumerable<Manufacturer> ReadManufacturers() => [];

        public Manufacturer ReadManufacturerById(int id)
        {
            return Manufacturer.CreateEntity(0, string.Empty);
        }
    }
}