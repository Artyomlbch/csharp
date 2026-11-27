using System.Globalization;
using System.Text.Json;
using AircraftIndustry.Exceptions;
using AircraftIndustry.Logging;
using AircraftIndustry.Storage;
using AircraftIndustry.UI;

namespace AircraftIndustry;

public class Program
{
    private const string ConfigPath = "hangar.json";

    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = new CultureInfo("ru-RU");

        Logger logger = new();
        ILogWriter consoleWriter = new ConsoleLogWriter();
        ILogWriter fileWriter = new FileLogWriter("log.txt");

        // подписываем источники вывода на событие логгера
        logger.MessageLogged += consoleWriter.Write;
        logger.MessageLogged += fileWriter.Write;

        AircraftIndustryException.Logger = logger;

        logger.Log("Программа запущена");

        HangarConfig? config = LoadConfig(logger);

        if (config is null)
        {
            logger.Log("Программа остановлена: файл конфигурации не был загруэен");
            return;
        }

        Hangar hangar = FleetFactory.CreateDemoHangar(config);
        logger.Log("Загружено аппаратов в ангар", hangar.OccupiedPlaces);

        ConsoleMenu menu = new(hangar, logger);
        await menu.RunAsync();

        logger.Log("Программа завершена");
    }

    private static HangarConfig? LoadConfig(Logger logger)
    {
        try
        {
            return HangarConfig.Load(ConfigPath);
        }
        catch (AircraftIndustryException)
        {
            return null;
        }
        catch (FileNotFoundException exception)
        {
            logger.Log(exception.Message, exception.FileName);
            return null;
        }
        catch (JsonException exception)
        {
            logger.Log("Неверный формат файла конфигурации", exception.Message);
            return null;
        }
    }
}