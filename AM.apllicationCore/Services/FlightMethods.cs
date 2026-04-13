using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using AM.apllicationCore.Domain;
using AM.apllicationCore.Interfaces;

namespace AM.apllicationCore.Services
{
    public class FlightMethods : IFlightMethods
    {
        public List<Flight> Flights { get; set; } = new List<Flight>();

        public List<DateTime> GetFlightDates(string destination)
        {
            var result = new List<DateTime>();
            for (int i = 0; i < Flights.Count; i++)
            {
                if (Flights[i].Destination == destination)
                    result.Add(Flights[i].FlightDate);
            }
            return result;
        }

        public List<DateTime> GetFlightDatesWithForeach(string destination)
        {
            var result = new List<DateTime>();
            foreach (var flight in Flights)
            {
                if (flight.Destination == destination)
                    result.Add(flight.FlightDate);
            }
            return result;
        }

        public void GetFlights(string filterType, string filterValue)
        {
            var prop = typeof(Flight).GetProperty(
                filterType,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (prop == null)
            {
                Console.WriteLine($"Attribut inconnu : {filterType}");
                return;
            }

            foreach (var flight in Flights)
            {
                if (MatchesFilter(flight, prop, filterValue))
                    Console.WriteLine(flight);
            }
        }

        private static bool MatchesFilter(Flight flight, PropertyInfo prop, string filterValue)
        {
            object? val = prop.GetValue(flight);
            if (val == null)
                return filterValue == "";

            if (val is string s)
                return s == filterValue;

            if (val is int intVal && int.TryParse(filterValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedInt))
                return intVal == parsedInt;

            if (val is double dbl)
            {
                if (double.TryParse(filterValue.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedDbl))
                    return Math.Abs(dbl - parsedDbl) < 1e-9;
                return dbl.ToString(CultureInfo.InvariantCulture) == filterValue;
            }

            if (val is DateTime dt)
            {
                if (DateTime.TryParse(filterValue, CultureInfo.GetCultureInfo("fr-FR"), DateTimeStyles.None, out var parsedDt))
                    return dt == parsedDt;
                if (DateTime.TryParse(filterValue, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out parsedDt))
                    return dt == parsedDt;
                return dt.ToString(CultureInfo.InvariantCulture) == filterValue;
            }

            return val.ToString() == filterValue;
        }
    }
}
