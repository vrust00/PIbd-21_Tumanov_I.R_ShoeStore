using ShoeStore.Entities;

namespace ShoeStore.Repositories;

public interface IShoeArrivalRepository
{
    IEnumerable<ShoeArrival> ReadShoeArrivals(DateTime? dateFrom = null, DateTime? dateTo = null, int? employeeId = null, int? shoeId = null);
    void CreateShoeArrival(ShoeArrival shoeArrival);
    void DeleteShoeArrival(int id);
}