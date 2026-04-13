using System;
using System.Collections.Generic;
using System.Text;

namespace AM.apllicationCore.Domain
{
    public class Travailler : Passengers
    {
        public string HealthInformation { get; set; }
        public string Nationality { get; set; }

        public override string ToString()
        {
            return base.ToString() + " , HealthInformation = " + this.HealthInformation;
        }

        public override string PassengerType()
        {
            return base.PassengerType() + " and i m a travailler";
        }
    }
}