using AM.apllicationCore.Domain;
using AM.apllicationCore.Services;

var service = new FlightMethods
{
    Flights = new List<Flight>(TestData.listFlights)
};

Console.WriteLine("=== GetFlightDates(\"Paris\") ");
foreach (var d in service.GetFlightDates("Paris"))
    Console.WriteLine(d);

Console.WriteLine();
Console.WriteLine("=== GetFlightDatesWithForeach(\"Paris\") — ");
foreach (var d in service.GetFlightDatesWithForeach("Paris"))
    Console.WriteLine(d);

Console.WriteLine();
Console.WriteLine("=== GetFlights(\"Destination\", \"Paris\") ===");
service.GetFlights("Destination", "Paris");

Console.WriteLine();
Console.WriteLine("=== GetFlights(\"EstimatedDuration\", \"105\") ===");
service.GetFlights("EstimatedDuration", "105");

Console.WriteLine();
Console.WriteLine("=== GetFlights(\"FlightId\", \"4\") ===");
service.GetFlights("FlightId", "4");
