using AircraftIndustry.Logging;

namespace AircraftIndustry.Exceptions;

public class AircraftIndustryException : Exception
{
    public static Logger? Logger { get; set; }

    public AircraftIndustryException(string message) : base(message)
    {
        Logger?.Log("Ошибка", message);
    }
}
