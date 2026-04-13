using System;
using System.Collections.Generic;
using System.Text;

namespace AM.apllicationCore.Domain
{
    public class Flight
    {
        public string Departure { get; set; }
        public string Destination { get; set; }
        public DateTime EffectiveArrival { get; set; }
        public double EstimatedDuration { get; set; }
        public DateTime FlightDate { get; set; }
        public int FlightId { get; set; }
        public Plane Myplane { get; set; }
        public ICollection<Passengers> passengers { get; set; }
        public override string ToString()
            {
                return "Flight Id = " + this.FlightId + " , Departure = " + this.Departure + " , Destination = " + this.Destination + " , EffectiveArrival = " + this.EffectiveArrival + " , EstimatedDuration = " + this.EstimatedDuration + " , FlightDate = " + this.FlightDate;
        }
    }
}
