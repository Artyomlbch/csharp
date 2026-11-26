using System.Text.Json;
using AircraftIndustry.Exceptions;

namespace AircraftIndustry.Storage;

public class HangarConfig
{
    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public static HangarConfig Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Файл конфигурации не найден", path);
        }

        string json = File.ReadAllText(path);
        HangarConfig? config = JsonSerializer.Deserialize<HangarConfig>(json);

        if (config is null)
        {
            throw new AircraftIndustryException("Файл конфигурации пуст");
        }

        if (string.IsNullOrWhiteSpace(config.Name) || string.IsNullOrWhiteSpace(config.Location))
        {
            throw new AircraftIndustryException("Необходимо указать название и местоположение ангара");
        }

        if (config.Capacity <= 0)
        {
            throw new AircraftIndustryException("Вместимость ангара должна быть больше 0");
        }

        return config;
    }
}
