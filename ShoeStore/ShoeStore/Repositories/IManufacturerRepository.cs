using ShoeStore.Entities;

namespace ShoeStore.Repositories;

public interface IManufacturerRepository
{
    IEnumerable<Manufacturer> ReadManufacturers();
    Manufacturer ReadManufacturerById(int id);
    void CreateManufacturer(Manufacturer manufacturer);
    void UpdateManufacturer(Manufacturer manufacturer);
    void DeleteManufacturer(int id);
}