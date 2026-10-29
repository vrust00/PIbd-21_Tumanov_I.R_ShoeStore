using ShoeStore.Entities;
using ShoeStore.Entities;

internal class ShoeSaleRepository : IShoeSaleRepository
{
    public void CreateShoeSale(ShoeSale shoeSale) { }

    public IEnumerable<ShoeSale> ReadShoeSales(DateTime? dateFrom = null, DateTime? dateTo = null, int? employeeId = null, int? shoeId = null)
    {
        return [];
    }
}