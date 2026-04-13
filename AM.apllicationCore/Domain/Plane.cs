using System;
using System.Collections.Generic;
using System.Text;

namespace AM.apllicationCore.Domain
{


    public enum PlanType { Boeing , Airbus }
    public class Plane
    {

        public int Capacity { get; set; }
        public DateTime ManufactureDate { get; set; }
        public PlanType PlaneType { get; set; }
        public int PlaneId { get; set; }

        public ICollection<Flight> Flights { get; set; }
        public override string ToString()
        {
            return "plane Id = " + this.PlaneId + " , Capacity = " + this.Capacity + " , date  = " + this.ManufactureDate + " , PlaneType = " + PlaneType;
        }


        public Plane(PlanType pt, int capacity,  DateTime date) {
            this.Capacity = capacity;
            this.ManufactureDate = date;
            this.PlaneType = pt;
        }

        public Plane()
        {
        }
    }
}
