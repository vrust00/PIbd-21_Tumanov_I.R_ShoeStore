using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ShoeStore.Entities;

namespace ShoeStore.Repositories.Implementations
{
    internal class ManufacturerRepository(DataContext context, ILogger<ManufacturerRepository> logger) : IManufacturerRepository
    {
        public IEnumerable<Manufacturer> ReadManufacturers()
        {
            var list = context.Manufacturers.AsNoTracking().ToList();
            logger.LogInformation("Прочитано производителей: {Count}", list.Count);
            return list;
        }

        public Manufacturer ReadManufacturerById(int id)
        {
            logger.LogInformation("Поиск производителя по Id={Id}", id);
            var manufacturer = context.Manufacturers.AsNoTracking().FirstOrDefault(m => m.Id == id);
            logger.LogInformation("Результат поиска производителя Id={Id}: {Found}", id, manufacturer != null);
            return manufacturer!;
        }

        public void CreateManufacturer(Manufacturer manufacturer)
        {
            logger.LogInformation("Создание производителя: {Name}", manufacturer.Name);
            context.Manufacturers.Add(manufacturer);
            context.SaveChanges();
            logger.LogInformation("Производитель создан с Id={Id}", manufacturer.Id);
        }

        public void UpdateManufacturer(Manufacturer manufacturer)
        {
            logger.LogInformation("Обновление производителя Id={Id}: {Name}", manufacturer.Id, manufacturer.Name);
            var existing = context.Manufacturers.FirstOrDefault(m => m.Id == manufacturer.Id);
            if (existing == null)
            {
                logger.LogWarning("Производитель Id={Id} не найден для обновления", manufacturer.Id);
                return;
            }

            existing.Name = manufacturer.Name;
            context.SaveChanges();
            logger.LogInformation("Производитель Id={Id} обновлён", manufacturer.Id);
        }

        public void DeleteManufacturer(int id)
        {
            logger.LogInformation("Удаление производителя Id={Id}", id);
            var existing = context.Manufacturers.FirstOrDefault(m => m.Id == id);
            if (existing == null)
            {
                logger.LogWarning("Производитель Id={Id} не найден для удаления", id);
                return;
            }

            context.Manufacturers.Remove(existing);
            context.SaveChanges();
            logger.LogInformation("Производитель Id={Id} удалён", id);
        }
    }
}
