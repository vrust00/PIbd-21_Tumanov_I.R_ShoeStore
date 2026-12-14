using ShoeStore.Entities;

namespace ShoeStore.Repositories;

public interface IShoeSaleRepository
{
    IEnumerable<ShoeSale> ReadShoeSales(DateTime? dateFrom = null, DateTime? dateTo = null, int? employeeId = null, int? shoeId = null);
    void CreateShoeSale(ShoeSale shoeSale);
}