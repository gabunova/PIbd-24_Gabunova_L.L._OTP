using Microsoft.Extensions.Logging;
using ProjectFuelAccounting.Reports.Builders;
using ProjectFuelAccounting.Repositories;

namespace ProjectFuelAccounting.Reports;

internal class ChartReport
{
    private readonly IRefuelRepository _refuelRepository;
    private readonly ILogger<ChartReport> _logger;

    public ChartReport(IRefuelRepository refuelRepository, ILogger<ChartReport> logger)
    {
        _refuelRepository = refuelRepository ?? throw new ArgumentNullException(nameof(refuelRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateChart(string filePath, DateTime dateTime)
    {
        _logger.LogInformation(
            "Формирование PDF-отчета. Файл: {FilePath}, Дата: {Date:dd.MM.yyyy}",
            filePath, dateTime);
        try
        {
            new PdfBuilder(filePath)
                .AddHeader("Статистика заправок за день")
                .AddParagraph($"Дата: {dateTime:dd.MM.yyyy}")
                .AddPieChart("Распределение заправленного топлива по автомобилям", GetData(dateTime))
                .Build();

            _logger.LogInformation("PDF-отчет успешно сформирован: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании PDF-документа");
            return false;
        }
    }

    private List<(string Caption, double Value)> GetData(DateTime dateTime)
    {
        var targetDate = dateTime.Date;

        return _refuelRepository
            .ReadRefuels()
            .Where(x => x.RefuelDate.ToLocalTime().Date == targetDate)
            .GroupBy(x => x.CarsId)
            .Select(g => (
                Caption: g.First().Car?.ToString() ?? $"Авто #{g.Key}",
                Value: g.Sum(x => x.FuelAmount)))
            .ToList();
    }
}