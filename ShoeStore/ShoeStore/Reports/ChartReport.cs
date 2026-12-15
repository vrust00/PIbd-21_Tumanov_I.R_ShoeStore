using Microsoft.Extensions.Logging;
using ShoeStore.Reports.Builders;
using ShoeStore.Repositories;

namespace ShoeStore.Reports
{
    public class ChartReport(
        IShoeRepository shoeRepository,
        IShoeSaleRepository shoeSaleRepository,
        ILogger<ChartReport> logger)
    {
        private readonly IShoeRepository _shoeRepository =
            shoeRepository ?? throw new ArgumentNullException(nameof(shoeRepository));
        private readonly IShoeSaleRepository _shoeSaleRepository =
            shoeSaleRepository ?? throw new ArgumentNullException(nameof(shoeSaleRepository));
        private readonly ILogger<ChartReport> _logger =
            logger ?? throw new ArgumentNullException(nameof(logger));

        public bool CreateReport(string filePath, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                _logger.LogWarning("Пустой путь к файлу отчета PDF");
                return false;
            }

            try
            {
                var chartData = GetData(date);

                new PdfBuilder(filePath)
                    .AddHeader($"Отчет по продажам за {date:dd.MM.yyyy}")
                    .AddPieChart("Распределение продаж по моделям обуви (шт.)", chartData)
                    .Build();

                _logger.LogInformation("Отчет PDF успешно сформирован: {FilePath}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчета PDF: {FilePath}", filePath);
                return false;
            }
        }

        private List<(string Caption, double Value)> GetData(DateTime date)
        {
            DateTime from = date.Date;
            DateTime to = date.Date.AddDays(1).AddTicks(-1);

            var shoesById = _shoeRepository
                .ReadShoes()
                .ToDictionary(s => s.Id, s => s.Name);

            return _shoeSaleRepository
                .ReadShoeSales(dateFrom: from, dateTo: to)
                .Where(s => s.Count > 0)
                .GroupBy(s => s.ShoeId)
                .Select(g => (
                    Caption: shoesById.GetValueOrDefault(g.Key, $"Обувь #{g.Key}"),
                    Value: (double)g.Sum(s => s.Count)))
                .OrderByDescending(x => x.Value)
                .ToList();
        }
    }
}
