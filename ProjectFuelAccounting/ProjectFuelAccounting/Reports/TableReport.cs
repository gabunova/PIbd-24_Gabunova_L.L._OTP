using Microsoft.Extensions.Logging;
using ProjectFuelAccounting.Reports.Builders;
using ProjectFuelAccounting.Repositories;

namespace ProjectFuelAccounting.Reports;

internal class TableReport
{
    private readonly ICarRepository _carRepository;
    private readonly IRefuelRepository _refuelRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly ILogger<TableReport> _logger;

    private static readonly string[] HeaderRow = ["Водитель", "Дата", "Заправлено (л)", "Израсходовано (л)"];

    public TableReport(
        ICarRepository carRepository,
        IRefuelRepository refuelRepository,
        IShiftRepository shiftRepository,
        ILogger<TableReport> logger)
    {
        _carRepository = carRepository ?? throw new ArgumentNullException(nameof(carRepository));
        _refuelRepository = refuelRepository ?? throw new ArgumentNullException(nameof(refuelRepository));
        _shiftRepository = shiftRepository ?? throw new ArgumentNullException(nameof(shiftRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateTable(string filePath, int carId, DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation(
            "Формирование Excel-отчета. Файл: {FilePath}, CarId: {CarId}, Период: {Start:dd.MM.yyyy} - {End:dd.MM.yyyy}",
            filePath, carId, startDate, endDate);
        try
        {
            var car = _carRepository.ReadCars().FirstOrDefault(x => x.Id == carId);
            var carInfo = car?.CarNumber ?? $"Авто #{carId}";

            new ExcelBuilder(filePath)
                .AddHeader("Сводка по заправкам и расходу ГСМ", 0, 4)
                .AddParagraph($"Гос.номер автомобиля: {carInfo}", 0)
                .AddParagraph($"за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 0)
                .AddTable([14, 12, 12, 14], GetData(carId, startDate, endDate))
                .Build();

            _logger.LogInformation("Excel-отчет успешно сформирован: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании Excel-документа");
            return false;
        }
    }

    private List<string[]> GetData(int carId, DateTime startDate, DateTime endDate)
    {
        var fromDate = startDate.Date;
        var toDate = endDate.Date;

        var refuels = _refuelRepository
            .ReadRefuels()
            .Where(x => x.CarsId == carId
                && x.RefuelDate.ToLocalTime().Date >= fromDate
                && x.RefuelDate.ToLocalTime().Date <= toDate)
            .Select(x => new
            {
                DriverName = x.Driver?.FullName ?? x.DriversId.ToString(),
                Date = x.RefuelDate.ToLocalTime(),
                FuelIn = (double?)x.FuelAmount,
                FuelOut = (double?)null
            });

        var shifts = _shiftRepository
            .ReadShifts()
            .Where(x => x.CarsId == carId
                && x.ShiftDate.ToLocalTime().Date >= fromDate
                && x.ShiftDate.ToLocalTime().Date <= toDate)
            .Select(x => new
            {
                DriverName = x.Driver?.FullName ?? x.DriversId.ToString(),
                Date = x.ShiftDate.ToLocalTime(),
                FuelIn = (double?)null,
                FuelOut = (double?)x.ShiftRoutes.Sum(sr => sr.FuelSpent)
            });

        var data = refuels
            .Concat(shifts)
            .OrderBy(x => x.Date)
            .ToList();

        var result = new List<string[]> { HeaderRow };
        result.AddRange(data.Select(x => new[]
        {
            x.DriverName,
            x.Date.ToString("dd.MM.yyyy HH:mm"),
            x.FuelIn?.ToString("F2") ?? string.Empty,
            x.FuelOut?.ToString("F2") ?? string.Empty
        }));

        result.Add(
        [
            "Итого",
            string.Empty,
            data.Sum(x => x.FuelIn ?? 0).ToString("F2"),
            data.Sum(x => x.FuelOut ?? 0).ToString("F2")
        ]);

        return result;
    }
}