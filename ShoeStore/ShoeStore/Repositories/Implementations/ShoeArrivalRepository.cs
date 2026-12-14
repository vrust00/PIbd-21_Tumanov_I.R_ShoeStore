using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ShoeStore.Entities;

namespace ShoeStore.Repositories.Implementations
{
    internal class ShoeArrivalRepository(DataContext context, ILogger<ShoeArrivalRepository> logger) : IShoeArrivalRepository
    {
        public IEnumerable<ShoeArrival> ReadShoeArrivals(DateTime? dateFrom = null, DateTime? dateTo = null, int? employeeId = null, int? shoeId = null)
        {
            logger.LogInformation("Чтение поступлений: dateFrom={DateFrom}, dateTo={DateTo}, employeeId={EmployeeId}, shoeId={ShoeId}",
                dateFrom, dateTo, employeeId, shoeId);

            var query = context.ShoeArrivals.AsNoTracking().Include(a => a.Items).AsQueryable();

            if (dateFrom.HasValue) query = query.Where(a => a.DateReceipt >= dateFrom.Value);
            if (dateTo.HasValue) query = query.Where(a => a.DateReceipt <= dateTo.Value);
            if (employeeId.HasValue) query = query.Where(a => a.EmployeeId == employeeId.Value);
            if (shoeId.HasValue) query = query.Where(a => a.Items.Any(i => i.ShoeId == shoeId.Value));

            var list = query.ToList();
            logger.LogInformation("Прочитано поступлений: {Count}", list.Count);
            return list;
        }

        public void CreateShoeArrival(ShoeArrival shoeArrival)
        {
            logger.LogInformation("Создание поступления: EmployeeId={EmployeeId}, позиций={Count}",
                shoeArrival.EmployeeId, shoeArrival.Items.Count());

            using var transaction = context.Database.BeginTransaction();
            try
            {
                context.ShoeArrivals.Add(shoeArrival);
                context.SaveChanges();
                transaction.Commit();
                logger.LogInformation("Поступление создано с Id={Id}", shoeArrival.Id);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                logger.LogError(ex, "Ошибка при создании поступления");
                throw;
            }
        }

        public void DeleteShoeArrival(int id)
        {
            logger.LogInformation("Удаление поступления Id={Id}", id);

            using var transaction = context.Database.BeginTransaction();
            try
            {
                var existing = context.ShoeArrivals.Include(a => a.Items).FirstOrDefault(a => a.Id == id);
                if (existing == null)
                {
                    logger.LogWarning("Поступление Id={Id} не найдено для удаления", id);
                    return;
                }

                context.ShoeArrivalItems.RemoveRange(existing.Items);
                context.ShoeArrivals.Remove(existing);
                context.SaveChanges();
                transaction.Commit();
                logger.LogInformation("Поступление Id={Id} удалено", id);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                logger.LogError(ex, "Ошибка при удалении поступления Id={Id}", id);
                throw;
            }
        }
    }
}
