using ShoeStore.Entities;
using ShoeStore.Entities;

internal class ShoeArrivalRepository : IShoeArrivalRepository
{
    public void CreateShoeArrival(ShoeArrival shoeArrival) { }
    public void DeleteShoeArrival(int id) { }

    public IEnumerable<ShoeArrival> ReadShoeArrivals(DateTime? dateFrom = null, DateTime? dateTo = null, int? employeeId = null, int? shoeId = null)
    {
        return [];
    }
}