using Microsoft.Extensions.Logging;
using ProjectFuelAccounting.Reports.Builders;
using ProjectFuelAccounting.Repositories;

namespace ProjectFuelAccounting.Reports;

internal class DocReport
{
    private readonly IDriverRepository _driverRepository;
    private readonly ICarRepository _carRepository;
    private readonly IRouteRepository _routeRepository;
    private readonly ILogger<DocReport> _logger;

    public DocReport(
        IDriverRepository driverRepository,
        ICarRepository carRepository,
        IRouteRepository routeRepository,
        ILogger<DocReport> logger)
    {
        _driverRepository = driverRepository ?? throw new ArgumentNullException(nameof(driverRepository));
        _carRepository = carRepository ?? throw new ArgumentNullException(nameof(carRepository));
        _routeRepository = routeRepository ?? throw new ArgumentNullException(nameof(routeRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateDoc(string filePath, bool includeDrivers, bool includeCars, bool includeRoutes)
    {
        _logger.LogInformation(
            "Формирование Word-отчета. Файл: {FilePath}, Водители: {Drivers}, Автомобили: {Cars}, Маршруты: {Routes}",
            filePath, includeDrivers, includeCars, includeRoutes);
        try
        {
            var builder = new WordBuilder(filePath)
                .AddHeader("Документ со справочниками");

            if (includeDrivers)
            {
                builder.AddHeader("Водители")
                    .AddTable([2600, 2200, 1400, 2000], GetDrivers());
            }

            if (includeCars)
            {
                builder.AddHeader("Автомобили")
                    .AddTable([2400, 2000, 1800, 2000], GetCars());
            }

            if (includeRoutes)
            {
                builder.AddHeader("Маршруты")
                    .AddTable([4600, 2400], GetRoutes());
            }

            builder.Build();
            _logger.LogInformation("Word-отчет успешно сформирован: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании Word-документа");
            return false;
        }
    }

    private List<string[]> GetDrivers()
    {
        return
        [
            ["ФИО", "Номер прав", "Стаж", "Категории"],
            .. _driverRepository
                .ReadDrivers()
                .Select(x => new[]
                {
                    x.FullName,
                    x.LicenseNumber,
                    x.Experience.ToString(),
                    x.AllowedCategory.ToString()
                })
        ];
    }

    private List<string[]> GetCars()
    {
        return
        [
            ["Марка", "Гос. номер", "Расход (л/100км)", "Категория"],
            .. _carRepository
                .ReadCars()
                .Select(x => new[]
                {
                    x.Brand,
                    x.CarNumber,
                    x.FuelRate.ToString("F2"),
                    x.Category.ToString()
                })
        ];
    }

    private List<string[]> GetRoutes()
    {
        return
        [
            ["Название маршрута", "Дистанция (км)"],
            .. _routeRepository
                .ReadRoutes()
                .Select(x => new[]
                {
                    x.Name,
                    x.Distance.ToString("F2")
                })
        ];
    }
}