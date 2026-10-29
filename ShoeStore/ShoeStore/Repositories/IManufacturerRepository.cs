using ShoeStore.Entities; 

public interface IManufacturerRepository
{
    IEnumerable<Manufacturer> ReadManufacturers();
    Manufacturer ReadManufacturerById(int id);
    void CreateManufacturer(Manufacturer manufacturer);
    void UpdateManufacturer(Manufacturer manufacturer);
    void DeleteManufacturer(int id);
}