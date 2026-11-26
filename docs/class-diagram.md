# Class diagram

```mermaid
classDiagram
    direction TB

    class IFlyable {
        <<interface>>
        +double MaxSpeedKmH
        +double MaxRangeKm
        +bool IsInFlight
        +TakeOff()
        +Land()
    }

    class IMaintainable {
        <<interface>>
        +IReadOnlyList~MaintenanceRecord~ MaintenanceHistory
        +bool NeedsMaintenance
        +PerformMaintenance(MaintenanceRecord record)
    }

    class Aircraft {
        <<abstract>>
        -List~MaintenanceRecord~ _maintenanceHistory
        -int _totalFlightHours
        +string RegistrationNumber
        +string Model
        +Manufacturer Manufacturer
        +Engine Engine
        +double MaxTakeoffWeightKg
        +double MaxSpeedKmH
        +double MaxRangeKm
        +bool IsInFlight
        +int TotalFlightHours
        +IReadOnlyList~MaintenanceRecord~ MaintenanceHistory
        +bool NeedsMaintenance
        +string Category
        +CalculateFlightHourCost()* decimal
        +DescribePurpose() string
        +TakeOff()
        +Land()
        +RegisterFlight(int hours)
        +CanCoverDistance(double distanceKm) bool
        +PerformMaintenance(MaintenanceRecord record)
    }

    class Airplane {
        <<abstract>>
        +double WingspanM
        +int EngineCount
        +double RequiredRunwayLengthM
        +string Category
        +GetTotalThrustKn() double
        +CanUseRunway(double runwayLengthM) bool
    }

    class Helicopter {
        <<abstract>>
        +double MainRotorDiameterM
        +int BladeCount
        +double HoverCeilingM
        +string Category
        +GetRotorDiscAreaM2() double
        +CanHoverAt(double altitudeM) bool
        +Hover(double altitudeM)
    }

    class PassengerAirplane {
        +int SeatCount
        +bool HasBusinessClass
        +CalculateFlightHourCost() decimal
        +DescribePurpose() string
        +CalculateRevenue(double loadFactor, decimal ticketPrice) decimal
    }

    class CargoAirplane {
        +double MaxPayloadKg
        +double CargoBayVolumeM3
        +bool HasLoadingRamp
        +CalculateFlightHourCost() decimal
        +DescribePurpose() string
        +CanCarry(double weightKg, double volumeM3) bool
    }

    class FighterJet {
        +int HardpointCount
        +double MaxMachNumber
        +double CombatRadiusKm
        +CalculateFlightHourCost() decimal
        +DescribePurpose() string
        +CanReachTarget(double targetDistanceKm) bool
    }

    class RescueHelicopter {
        +int StretcherCount
        +bool HasRescueHoist
        +bool HasNightVisionEquipment
        +CalculateFlightHourCost() decimal
        +DescribePurpose() string
        +IsReadyForMission(bool isNightTime, bool requiresHoisting) bool
    }

    class TransportHelicopter {
        +double MaxPayloadKg
        +double ExternalSlingCapacityKg
        +CalculateFlightHourCost() decimal
        +DescribePurpose() string
        +DetermineTransportMethod(double weightKg) string
    }

    class Engine {
        -double _thrustKn
        -int _serviceLifeHours
        +string Model
        +EngineType Type
        +double ThrustKn
        +int ServiceLifeHours
    }

    class EngineType {
        <<enumeration>>
        Turbofan
        Turboprop
        Turboshaft
        Piston
    }

    class Manufacturer {
        +string Name
        +string Country
        +int FoundationYear
    }

    class MaintenanceRecord {
        +DateTime Date
        +string Description
        +decimal Cost
        +int FlightHoursAtService
    }

    class IEnumerable~T~ {
        <<interface>>
        +GetEnumerator() IEnumerator~T~
    }

    class IReadOnlyFleet~T~ {
        <<interface>>
        +int Count
        +T this[int index]
    }

    class FleetCollection~T~ {
        -T[] _items
        -int _count
        +int Count
        +T this[int index]
        +Add(T item)
        +Remove(T item) bool
        +Sort(AircraftComparison~T~ comparison)
        +FindMax(Func~T, double~ selector) T
        +ForEach(Action~T~ action)
        +GetEnumerator() IEnumerator~T~
    }

    class AircraftComparison~T~ {
        <<delegate>>
        +Invoke(T first, T second) int
    }

    class IAircraftFilter~T~ {
        <<interface>>
        +IsMatch(T aircraft) bool
    }

    class MinRangeFilter {
        -double _minRangeKm
        +IsMatch(Aircraft aircraft) bool
    }

    class Hangar {
        -FleetCollection~Aircraft~ _fleet
        +string Name
        +string Location
        +int Capacity
        +int OccupiedPlaces
        +int FreePlaces
        +IReadOnlyFleet~Aircraft~ Fleet
        +Register(Aircraft aircraft) bool
        +Remove(string registrationNumber) bool
        +FindByRegistration(string registrationNumber) Aircraft
        +FindByManufacturer(string manufacturerName) List~Aircraft~
        +GetAircraftNeedingMaintenance() List~Aircraft~
        +FindSuitableAircraft(FlightRequest request) List~Aircraft~
        +CalculateTotalFleetHourCost() decimal
        +GetLongestRangeAircraft() Aircraft
        +GetFleetStatistics() Dictionary~string, int~
    }

    class FlightRequest {
        +string DeparturePoint
        +string Destination
        +double DistanceKm
        +int RequiredSeats
        +double RequiredPayloadKg
        +double AvailableRunwayLengthM
        +EstimateDurationHours(double cruiseSpeedKmH) double
    }

    class HangarConfig {
        +string Name
        +string Location
        +int Capacity
        +Load(string path)$ HangarConfig
    }

    class FleetFactory {
        <<static>>
        +CreateDemoHangar(HangarConfig config)$ Hangar
        +CreateDemoFleet()$ List~Aircraft~
    }

    class Logger {
        +event Action~string~ MessageLogged
        +Log(T value)
        +Log(string message, T data)
    }

    class ILogWriter {
        <<interface>>
        +Write(string message)
    }

    class ConsoleLogWriter {
        +Write(string message)
    }

    class FileLogWriter {
        -string _path
        +Write(string message)
    }

    class Exception {
        +string Message
    }

    class AircraftIndustryException {
        +Logger Logger$
        +AircraftIndustryException(string message)
    }

    class ConsoleMenu {
        -Hangar _hangar
        -Logger _logger
        +Run()
        -PrintMenu()
        -ShowFleet()
        -ShowPolymorphismDemo()
        -ShowFlightHourCosts()
        -SearchByManufacturer()
        -ProcessFlightRequest()
        -ShowRequestResult(FlightRequest request)
        -ShowMaintenanceDemo()
        -ShowStatistics()
        -ShowGenericsDemo()
        -ShowSorting()
        -CompareByRange(Aircraft first, Aircraft second)$ int
        -CompareBySpeed(Aircraft first, Aircraft second)$ int
        -CompareByFlightHourCost(Aircraft first, Aircraft second)$ int
        -PrintAircraftShort(Aircraft aircraft)$
    }

    class Program {
        -string ConfigPath$
        +Main(string[] args)$
        -LoadConfig(Logger logger)$ HangarConfig
    }

    IFlyable <|.. Aircraft
    IMaintainable <|.. Aircraft
    Aircraft <|-- Airplane
    Aircraft <|-- Helicopter
    Airplane <|-- PassengerAirplane
    Airplane <|-- CargoAirplane
    Airplane <|-- FighterJet
    Helicopter <|-- RescueHelicopter
    Helicopter <|-- TransportHelicopter
    Aircraft --> Manufacturer
    Aircraft --> Engine
    Aircraft *-- MaintenanceRecord
    Engine --> EngineType

    IEnumerable <|-- IReadOnlyFleet
    IReadOnlyFleet <|.. FleetCollection
    FleetCollection o-- Aircraft
    FleetCollection ..> AircraftComparison
    IAircraftFilter <|.. MinRangeFilter

    Hangar *-- FleetCollection
    Hangar ..> FlightRequest
    FleetFactory ..> Hangar : creates
    FleetFactory ..> HangarConfig
    HangarConfig ..> AircraftIndustryException : throws
    Exception <|-- AircraftIndustryException
    AircraftIndustryException --> Logger

    ILogWriter <|.. ConsoleLogWriter
    ILogWriter <|.. FileLogWriter

    ConsoleMenu --> Hangar
    ConsoleMenu --> Logger
    ConsoleMenu ..> MinRangeFilter
    Program ..> ConsoleMenu
    Program ..> FleetFactory
    Program ..> HangarConfig
    Program ..> Logger
    Program ..> ILogWriter
```
