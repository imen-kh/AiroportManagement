using System;
using System.Collections.Generic;
using AM.apllicationCore.Domain;

namespace AM.apllicationCore.Interfaces
{
    public interface IFlightMethods
    {
        List<DateTime> GetFlightDates(string destination);

        /// <summary>Même logique que GetFlightDates, exprimée avec foreach (consigne II.2).</summary>
        List<DateTime> GetFlightDatesWithForeach(string destination);

        void GetFlights(string filterType, string filterValue);
    }
}
