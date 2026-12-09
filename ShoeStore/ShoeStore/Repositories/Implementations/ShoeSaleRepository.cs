using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ShoeStore.Entities;

namespace ShoeStore.Repositories.Implementations
{
    internal class ShoeSaleRepository(DataContext context, ILogger<ShoeSaleRepository> logger) : IShoeSaleRepository
    {
        public IEnumerable<ShoeSale> ReadShoeSales(DateTime? dateFrom = null, DateTime? dateTo = null, int? employeeId = null, int? shoeId = null)
        {
            logger.LogInformation("Чтение продаж: dateFrom={DateFrom}, dateTo={DateTo}, employeeId={EmployeeId}, shoeId={ShoeId}",
                dateFrom, dateTo, employeeId, shoeId);

            var query = context.ShoeSales.AsNoTracking().AsQueryable();

            if (dateFrom.HasValue) query = query.Where(s => s.SaleDate >= dateFrom.Value);
            if (dateTo.HasValue) query = query.Where(s => s.SaleDate <= dateTo.Value);
            if (employeeId.HasValue) query = query.Where(s => s.EmployeeId == employeeId.Value);
            if (shoeId.HasValue) query = query.Where(s => s.ShoeId == shoeId.Value);

            var list = query.ToList();
            logger.LogInformation("Прочитано продаж: {Count}", list.Count);
            return list;
        }

        public void CreateShoeSale(ShoeSale shoeSale)
        {
            logger.LogInformation("Создание продажи: ShoeId={ShoeId}, EmployeeId={EmployeeId}, Size={Size}, Count={Count}",
                shoeSale.ShoeId, shoeSale.EmployeeId, shoeSale.Size, shoeSale.Count);
            context.ShoeSales.Add(shoeSale);
            context.SaveChanges();
            logger.LogInformation("Продажа создана с Id={Id}", shoeSale.Id);
        }
    }
}
