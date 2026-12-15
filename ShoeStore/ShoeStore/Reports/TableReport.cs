using Microsoft.Extensions.Logging;
using ShoeStore.Reports.Builders;
using ShoeStore.Repositories;

namespace ShoeStore.Reports
{
    public class TableReport(
        IShoeRepository shoeRepository,
        IShoeArrivalRepository shoeArrivalRepository,
        IShoeSaleRepository shoeSaleRepository,
        ILogger<TableReport> logger)
    {
        private readonly IShoeRepository _shoeRepository =
            shoeRepository ?? throw new ArgumentNullException(nameof(shoeRepository));
        private readonly IShoeArrivalRepository _shoeArrivalRepository =
            shoeArrivalRepository ?? throw new ArgumentNullException(nameof(shoeArrivalRepository));
        private readonly IShoeSaleRepository _shoeSaleRepository =
            shoeSaleRepository ?? throw new ArgumentNullException(nameof(shoeSaleRepository));
        private readonly ILogger<TableReport> _logger =
            logger ?? throw new ArgumentNullException(nameof(logger));

        public bool CreateReport(string filePath, int shoeId, DateTime dateFrom, DateTime dateTo)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                _logger.LogWarning("Пустой путь к файлу отчета Excel");
                return false;
            }

            try
            {
                var shoe = _shoeRepository.ReadShoes().FirstOrDefault(s => s.Id == shoeId);
                string shoeName = shoe?.Name ?? $"Обувь #{shoeId}";

                var rows = GetData(shoeId, dateFrom, dateTo);

                using var builder = new ExcelBuilder(filePath);
                builder
                    .AddHeader("Отчет по движению обуви за период", startIndex: 0, count: 3)
                    .AddParagraph($"Модель: {shoeName} | Период: {dateFrom:dd.MM.yyyy} - {dateTo:dd.MM.yyyy}")
                    .AddTable([20, 24, 24], rows)
                    .Build();

                _logger.LogInformation("Отчет Excel успешно сформирован: {FilePath}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчета Excel: {FilePath}", filePath);
                return false;
            }
        }

        private List<string[]> GetData(int shoeId, DateTime dateFrom, DateTime dateTo)
        {
            DateTime from = dateFrom.Date;
            DateTime to = dateTo.Date.AddDays(1).AddTicks(-1);

            var arrivals = _shoeArrivalRepository
                .ReadShoeArrivals(dateFrom: from, dateTo: to, shoeId: shoeId)
                .ToList();

            var sales = _shoeSaleRepository
                .ReadShoeSales(dateFrom: from, dateTo: to, shoeId: shoeId)
                .ToList();

            var dates = arrivals
                .Select(a => a.DateReceipt.Date)
                .Union(sales.Select(s => s.SaleDate.Date))
                .OrderBy(d => d)
                .ToList();

            var dailyStats = dates
                .Select(d => (
                    Date: d,
                    Arrived: arrivals
                        .Where(a => a.DateReceipt.Date == d)
                        .SelectMany(a => a.Items)
                        .Where(i => i.ShoeId == shoeId)
                        .Sum(i => i.Count),
                    Sold: sales
                        .Where(s => s.SaleDate.Date == d)
                        .Sum(s => s.Count)))
                .ToList();

            var result = new List<string[]>
            {
                new[] { "Дата", "Поступление (шт.)", "Продажа (шт.)" }
            };

            foreach (var row in dailyStats)
            {
                result.Add(
                [
                    row.Date.ToString("dd.MM.yyyy"),
                    row.Arrived.ToString(),
                    row.Sold.ToString()
                ]);
            }

            result.Add(
            [
                "Всего",
                dailyStats.Sum(x => x.Arrived).ToString(),
                dailyStats.Sum(x => x.Sold).ToString()
            ]);

            return result;
        }
    }
}
