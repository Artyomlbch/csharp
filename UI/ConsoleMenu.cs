using AircraftIndustry.Collections;
using AircraftIndustry.Components;
using AircraftIndustry.Domain;
using AircraftIndustry.Interfaces;
using AircraftIndustry.Logging;
using AircraftIndustry.Storage;

namespace AircraftIndustry.UI;

// консольный интерфейс взаимодействия с ангаром
public class ConsoleMenu
{
    // ангар, с которым работает пользователь
    private readonly Hangar _hangar;

    // логгер для записи этапов работы
    private readonly Logger _logger;

    // создаёт меню для работы с заданным ангаром
    public ConsoleMenu(Hangar hangar, Logger logger)
    {
        _hangar = hangar;
        _logger = logger;
    }

    // запускает главный цикл работы приложения
    public async Task RunAsync()
    {
        bool exitRequested = false;

        while (!exitRequested)
        {
            PrintMenu();
            string? choice = Console.ReadLine();

            Console.WriteLine();
            _logger.Log("Выбран пункт меню", choice);

            switch (choice)
            {
                case "1":
                    ShowFleet();
                    break;
                case "2":
                    ShowPolymorphismDemo();
                    break;
                case "3":
                    ShowFlightHourCosts();
                    break;
                case "4":
                    SearchByManufacturer();
                    break;
                case "5":
                    ProcessFlightRequest();
                    break;
                case "6":
                    ShowMaintenanceDemo();
                    break;
                case "7":
                    ShowStatistics();
                    break;
                case "8":
                    ShowGenericsDemo();
                    break;
                case "9":
                    await ShowSortingAsync();
                    break;
                case "0":
                    exitRequested = true;
                    Console.WriteLine("Работа завершена");
                    break;
                default:
                    Console.WriteLine("Неизвестный пункт меню");
                    break;
            }

            Console.WriteLine();
        }
    }

    // выводит список доступных команд
    private void PrintMenu()
    {
        Console.WriteLine(_hangar);
        Console.WriteLine("1. Показать парк техники");
        Console.WriteLine("2. Демонстрация полиморфизма");
        Console.WriteLine("3. Стоимость лётного часа");
        Console.WriteLine("4. Поиск по производителю");
        Console.WriteLine("5. Подбор техники под заявку");
        Console.WriteLine("6. Наработка и техобслуживание");
        Console.WriteLine("7. Статистика парка");
        Console.WriteLine("8. Обобщённая коллекция");
        Console.WriteLine("9. Сортировка и сравнение");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите пункт: ");
    }

    // выводит полный список аппаратов ангара
    private void ShowFleet()
    {
        Console.WriteLine("Парк техники:");

        foreach (Aircraft aircraft in _hangar.Fleet)
        {
            Console.WriteLine(aircraft);
        }
    }

    // демонстрирует полиморфное поведение: одинаковый вызов
    // приводит к выполнению реализации конкретного типа техники
    private void ShowPolymorphismDemo()
    {
        foreach (Aircraft aircraft in _hangar.Fleet)
        {
            Console.WriteLine($"{aircraft.RegistrationNumber}: {aircraft.DescribePurpose()}");
        }

        Console.WriteLine();

        foreach (Aircraft aircraft in _hangar.Fleet)
        {
            aircraft.TakeOff();

            if (aircraft is Helicopter helicopter)
            {
                helicopter.Hover(1500);
            }
            else if (aircraft is Airplane airplane)
            {
                Console.WriteLine(
                    $"[{airplane.RegistrationNumber}] Суммарная тяга: " +
                    $"{airplane.GetTotalThrustKn():F1} кН");
            }

            aircraft.Land();

            Console.WriteLine();
        }
    }

    // выводит стоимость лётного часа по каждому аппарату и суммарно
    private void ShowFlightHourCosts()
    {
        Console.WriteLine("Стоимость лётного часа:");

        foreach (Aircraft aircraft in _hangar.Fleet)
        {
            Console.WriteLine(
                $"{aircraft.Model,-28} {aircraft.CalculateFlightHourCost(),12:N2} у.е");
        }

        Console.WriteLine($"{"Итого по парку",-28} {_hangar.CalculateTotalFleetHourCost(),12:N2} у.е");
    }

    // выполняет поиск техники по названию производителя
    private void SearchByManufacturer()
    {
        Console.Write("Введите название производителя: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Название не задано");
            return;
        }

        List<Aircraft> found = _hangar.FindByManufacturer(name.Trim());

        if (found.Count == 0)
        {
            Console.WriteLine("Техника указанного производителя не найдена");
            return;
        }

        foreach (Aircraft aircraft in found)
        {
            Console.WriteLine(aircraft);
        }
    }

    // демонстрирует подбор техники под заявку на рейс
    private void ProcessFlightRequest()
    {
        FlightRequest passengerRequest = new(
            departurePoint: "Рига",
            destination: "Барселона",
            distanceKm: 2200,
            requiredSeats: 140,
            requiredPayloadKg: 0,
            availableRunwayLengthM: 3200);

        FlightRequest cargoRequest = new(
            departurePoint: "Рига",
            destination: "Стамбул",
            distanceKm: 2100,
            requiredSeats: 0,
            requiredPayloadKg: 30000,
            availableRunwayLengthM: 3000);

        ShowRequestResult(passengerRequest);
        Console.WriteLine();
        ShowRequestResult(cargoRequest);
    }

    // выводит результат подбора техники под конкретную заявку
    private void ShowRequestResult(FlightRequest request)
    {
        Console.WriteLine($"Заявка: {request}");

        List<Aircraft> suitable = _hangar.FindSuitableAircraft(request);

        if (suitable.Count == 0)
        {
            Console.WriteLine("  Подходящей техники не найдено");
            return;
        }

        foreach (Aircraft aircraft in suitable)
        {
            double hours = request.EstimateDurationHours(aircraft.MaxSpeedKmH);
            decimal flightCost = aircraft.CalculateFlightHourCost() * (decimal)hours;

            Console.WriteLine(
                $"  {aircraft.Model}: {hours:F1} ч, стоимость рейса {flightCost:N2} у.е");
        }
    }

    // демонстрирует учёт наработки и техническое обслуживание
    private void ShowMaintenanceDemo()
    {
        Console.WriteLine("Регистрация налёта:");

        Random random = new(42);

        foreach (Aircraft aircraft in _hangar.Fleet)
        {
            int hours = random.Next(100, 800);
            aircraft.RegisterFlight(hours);

            Console.WriteLine(
                $"{aircraft.RegistrationNumber}: налёт {aircraft.TotalFlightHours} ч, " +
                $"ТО {(aircraft.NeedsMaintenance ? "требуется" : "не требуется")}");
        }

        Console.WriteLine();
        Console.WriteLine("Проведение обслуживания:");

        List<Aircraft> needMaintenance = _hangar.GetAircraftNeedingMaintenance();

        if (needMaintenance.Count == 0)
        {
            Console.WriteLine("Вся техника исправна");
            return;
        }

        foreach (Aircraft aircraft in needMaintenance)
        {
            MaintenanceRecord record = new(
                date: DateTime.Now,
                description: "Плановое обслуживание по наработке",
                cost: aircraft.CalculateFlightHourCost() * 3,
                flightHoursAtService: aircraft.TotalFlightHours);

            aircraft.PerformMaintenance(record);
            Console.WriteLine($"  {record}");
        }
    }

    // выводит статистику по парку техники
    private void ShowStatistics()
    {
        Console.WriteLine("Статистика парка:");

        foreach (KeyValuePair<string, int> entry in _hangar.GetFleetStatistics())
        {
            Console.WriteLine($"{entry.Key}: {entry.Value} шт");
        }

        Aircraft? longestRange = _hangar.GetLongestRangeAircraft();

        if (longestRange is not null)
        {
            Console.WriteLine(
                $"Наибольшая дальность: {longestRange.Model} " +
                $"({longestRange.MaxRangeKm:N0} км)");
        }

        Console.WriteLine($"Свободных мест в ангаре: {_hangar.FreePlaces}");
    }

    // демонстрация обобщённой коллекции, ковариантности и контравариантности
    private void ShowGenericsDemo()
    {
        // коллекция только из грузовых самолётов
        FleetCollection<CargoAirplane> cargoFleet = new();

        foreach (Aircraft aircraft in _hangar.Fleet)
        {
            if (aircraft is CargoAirplane cargoAirplane)
            {
                cargoFleet.Add(cargoAirplane);
            }
        }

        // ковариантность: CargoAirplane -> Aircraft,
        // поэтому IReadOnlyFleet<CargoAirplane> -> IReadOnlyFleet<Aircraft>
        IReadOnlyFleet<Aircraft> fleet = cargoFleet;

        Console.WriteLine($"Ковариантность: грузовые самолёты как IReadOnlyFleet<Aircraft> ({fleet.Count} шт.)");

        for (int i = 0; i < fleet.Count; i++)
        {
            Console.WriteLine($"  {fleet[i].Model}, дальность {fleet[i].MaxRangeKm:N0} км");
        }

        // контравариантность: фильтр написан для Aircraft,
        // но используется как фильтр для CargoAirplane
        const double minRangeKm = 5000;
        IAircraftFilter<Aircraft> rangeFilter = new MinRangeFilter(minRangeKm);
        IAircraftFilter<CargoAirplane> cargoFilter = rangeFilter;

        Console.WriteLine($"Контравариантность: IAircraftFilter<Aircraft> как IAircraftFilter<CargoAirplane>, дальность от {minRangeKm:N0} км");

        foreach (CargoAirplane cargo in cargoFleet)
        {
            if (cargoFilter.IsMatch(cargo))
            {
                Console.WriteLine($"  {cargo.Model}, груз до {cargo.MaxPayloadKg:N0} кг");
            }
        }
    }

    // сортировка и сравнение аппаратов по условию, которое выбирает пользователь
    private async Task ShowSortingAsync()
    {
        Console.WriteLine("Условие сортировки:");
        Console.WriteLine("1. Дальность полёта");
        Console.WriteLine("2. Максимальная скорость");
        Console.WriteLine("3. Стоимость лётного часа");
        Console.Write("Выберите условие: ");

        // условие сравнения выбирается здесь, вне коллекции,
        // и передаётся в неё делегатом
        AircraftComparison<Aircraft> comparison;

        switch (Console.ReadLine())
        {
            case "1":
                comparison = CompareByRange;
                break;
            case "2":
                comparison = CompareBySpeed;
                break;
            case "3":
                comparison = CompareByFlightHourCost;
                break;
            default:
                Console.WriteLine("Неизвестное условие");
                return;
        }

        // сортируем копию, чтобы не менять порядок аппаратов в ангаре
        FleetCollection<Aircraft> fleet = new();

        foreach (Aircraft aircraft in _hangar.Fleet)
        {
            fleet.Add(aircraft);
        }

        BackgroundLogger backgroundLogger = new(_logger);
        await fleet.SortAsync(comparison, backgroundLogger.Enqueue);
        backgroundLogger.Complete();

        // Action<Aircraft>: действие, которое выполняется для каждого аппарата
        fleet.ForEach(PrintAircraftShort);

        // Func<Aircraft, double>: признак, по которому сравниваются аппараты
        Aircraft? fastest = fleet.FindMax(a => a.MaxSpeedKmH);
        Aircraft? longestRange = fleet.FindMax(a => a.MaxRangeKm);

        Console.WriteLine($"Самый быстрый: {fastest?.Model}");
        Console.WriteLine($"Наибольшая дальность: {longestRange?.Model}");
    }

    // условия сравнения для сортировки, подходят под делегат AircraftComparison<Aircraft>
    private static int CompareByRange(Aircraft first, Aircraft second) =>
        first.MaxRangeKm.CompareTo(second.MaxRangeKm);

    private static int CompareBySpeed(Aircraft first, Aircraft second) =>
        first.MaxSpeedKmH.CompareTo(second.MaxSpeedKmH);

    private static int CompareByFlightHourCost(Aircraft first, Aircraft second) =>
        first.CalculateFlightHourCost().CompareTo(second.CalculateFlightHourCost());

    // выводит аппарат одной строкой, подходит под Action<Aircraft>
    private static void PrintAircraftShort(Aircraft aircraft) =>
        Console.WriteLine(
            $"  {aircraft.Model,-28} дальность {aircraft.MaxRangeKm,6:N0} км, " +
            $"скорость {aircraft.MaxSpeedKmH,5:N0} км/ч, " +
            $"час {aircraft.CalculateFlightHourCost(),10:N2} у.е");
}