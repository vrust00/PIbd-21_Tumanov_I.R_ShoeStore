using ShoeStore.Entities;
using ShoeStore.Entities;

public interface IShoeArrivalRepository
{
    IEnumerable<ShoeArrival> ReadShoeArrivals(DateTime? dateFrom = null, DateTime? dateTo = null, int? employeeId = null, int? shoeId = null);
    void CreateShoeArrival(ShoeArrival shoeArrival);
    void DeleteShoeArrival(int id);
}