using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ShoeStore.Entities;

namespace ShoeStore.Repositories.Implementations
{
    internal class ShoeRepository(DataContext context, ILogger<ShoeRepository> logger) : IShoeRepository
    {
        public IEnumerable<Shoe> ReadShoes()
        {
            var list = context.Shoes.AsNoTracking().ToList();
            logger.LogInformation("Прочитано моделей обуви: {Count}", list.Count);
            return list;
        }

        public Shoe ReadShoeById(int id)
        {
            logger.LogInformation("Поиск обуви по Id={Id}", id);
            var shoe = context.Shoes.AsNoTracking().FirstOrDefault(s => s.Id == id);
            logger.LogInformation("Результат поиска обуви Id={Id}: {Found}", id, shoe != null);
            return shoe!;
        }

        public void CreateShoe(Shoe shoe)
        {
            logger.LogInformation("Создание обуви: {Name}, ManufacturerId={ManufacturerId}, Price={Price}, Category={Category}",
                shoe.Name, shoe.ManufacturerId, shoe.Price, shoe.Category);
            context.Shoes.Add(shoe);
            context.SaveChanges();
            logger.LogInformation("Обувь создана с Id={Id}", shoe.Id);
        }

        public void UpdateShoe(Shoe shoe)
        {
            logger.LogInformation("Обновление обуви Id={Id}: {Name}, ManufacturerId={ManufacturerId}, Price={Price}, Category={Category}",
                shoe.Id, shoe.Name, shoe.ManufacturerId, shoe.Price, shoe.Category);
            var existing = context.Shoes.FirstOrDefault(s => s.Id == shoe.Id);
            if (existing == null)
            {
                logger.LogWarning("Обувь Id={Id} не найдена для обновления", shoe.Id);
                return;
            }

            existing.ManufacturerId = shoe.ManufacturerId;
            existing.Name = shoe.Name;
            existing.Price = shoe.Price;
            existing.Category = shoe.Category;
            context.SaveChanges();
            logger.LogInformation("Обувь Id={Id} обновлена", shoe.Id);
        }

        public void DeleteShoe(int id)
        {
            logger.LogInformation("Удаление обуви Id={Id}", id);
            var existing = context.Shoes.FirstOrDefault(s => s.Id == id);
            if (existing == null)
            {
                logger.LogWarning("Обувь Id={Id} не найдена для удаления", id);
                return;
            }

            context.Shoes.Remove(existing);
            context.SaveChanges();
            logger.LogInformation("Обувь Id={Id} удалена", id);
        }
    }
}
