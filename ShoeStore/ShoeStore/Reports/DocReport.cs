using Microsoft.Extensions.Logging;
using ShoeStore.Entities.Enums;
using ShoeStore.Reports.Builders;
using ShoeStore.Repositories;

namespace ShoeStore.Reports
{
    public class DocReport(
        IManufacturerRepository manufacturerRepository,
        IShoeRepository shoeRepository,
        IEmployeeRepository employeeRepository,
        ILogger<DocReport> logger)
    {
        private readonly IManufacturerRepository _manufacturerRepository =
            manufacturerRepository ?? throw new ArgumentNullException(nameof(manufacturerRepository));
        private readonly IShoeRepository _shoeRepository =
            shoeRepository ?? throw new ArgumentNullException(nameof(shoeRepository));
        private readonly IEmployeeRepository _employeeRepository =
            employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
        private readonly ILogger<DocReport> _logger =
            logger ?? throw new ArgumentNullException(nameof(logger));

        public bool CreateReport(string filePath, bool includeManufacturers, bool includeShoes, bool includeEmployees)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                _logger.LogWarning("Пустой путь к файлу отчета Word");
                return false;
            }

            if (!includeManufacturers && !includeShoes && !includeEmployees)
            {
                _logger.LogWarning("Не выбрано ни одного справочника для отчета Word");
                return false;
            }

            try
            {
                using var builder = new WordBuilder(filePath);
                builder.AddHeader("Справочники обувного магазина");

                if (includeManufacturers)
                {
                    AddManufacturersSection(builder);
                }

                if (includeShoes)
                {
                    AddShoesSection(builder);
                }

                if (includeEmployees)
                {
                    AddEmployeesSection(builder);
                }

                builder.Build();
                _logger.LogInformation("Отчет Word успешно сформирован: {FilePath}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчета Word: {FilePath}", filePath);
                return false;
            }
        }

        private void AddManufacturersSection(WordBuilder builder)
        {
            builder.AddParagraph("Производители", isBold: true);

            var rows = new List<string[]>
            {
                new[] { "Код", "Название" }
            };

            rows.AddRange(_manufacturerRepository
                .ReadManufacturers()
                .OrderBy(m => m.Id)
                .Select(m => new[] { m.Id.ToString(), m.Name }));

            builder.AddTable([1500, 7500], rows);
        }

        private void AddShoesSection(WordBuilder builder)
        {
            builder.AddParagraph("Обувь", isBold: true);

            var manufacturers = _manufacturerRepository
                .ReadManufacturers()
                .ToDictionary(m => m.Id, m => m.Name);

            var rows = new List<string[]>
            {
                new[] { "Код", "Название", "Производитель", "Цена", "Категория" }
            };

            rows.AddRange(_shoeRepository
                .ReadShoes()
                .OrderBy(s => s.Id)
                .Select(s => new[]
                {
                    s.Id.ToString(),
                    s.Name,
                    manufacturers.GetValueOrDefault(s.ManufacturerId, $"#{s.ManufacturerId}"),
                    s.Price.ToString("N2"),
                    FormatCategory(s.Category)
                }));

            builder.AddTable([900, 2600, 2200, 1300, 2000], rows);
        }

        private void AddEmployeesSection(WordBuilder builder)
        {
            builder.AddParagraph("Сотрудники", isBold: true);

            var rows = new List<string[]>
            {
                new[] { "Код", "Фамилия", "Имя", "Должность" }
            };

            rows.AddRange(_employeeRepository
                .ReadEmployees()
                .OrderBy(e => e.Id)
                .Select(e => new[]
                {
                    e.Id.ToString(),
                    e.LastName,
                    e.FirstName,
                    FormatPost(e.Post)
                }));

            builder.AddTable([1000, 2800, 2800, 2400], rows);
        }

        private static string FormatPost(EmployeePost post) => post switch
        {
            EmployeePost.Cashier => "Кассир",
            EmployeePost.Manager => "Менеджер",
            EmployeePost.Director => "Директор",
            _ => "Не указана"
        };

        private static string FormatCategory(ShoeCategory category)
        {
            if (category == ShoeCategory.None)
            {
                return "Не указана";
            }

            var labels = new List<string>();
            if (category.HasFlag(ShoeCategory.Male)) labels.Add("Мужская");
            if (category.HasFlag(ShoeCategory.Female)) labels.Add("Женская");
            if (category.HasFlag(ShoeCategory.Kids)) labels.Add("Детская");
            if (category.HasFlag(ShoeCategory.Sport)) labels.Add("Спортивная");
            if (category.HasFlag(ShoeCategory.Casual)) labels.Add("Повседневная");
            if (category.HasFlag(ShoeCategory.Winter)) labels.Add("Зимняя");

            return labels.Count > 0 ? string.Join(", ", labels) : category.ToString();
        }
    }
}
