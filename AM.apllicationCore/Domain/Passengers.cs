using System;
using System.Collections.Generic;
using System.Text;

namespace AM.apllicationCore.Domain
{
    public class Passengers
    {
        public DateTime BirthDate { get; set; }
        public string EmailAddress { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PassportNumber { get; set; }
        public string TelNumber { get; set; }
        public ICollection<Flight> Flights { get; set; }

        public override string ToString()
        {
            return "FirstName = " + this.FirstName + " , LastName = " + this.LastName + " , BirthDate = " + this.BirthDate + " , EmailAddress = " + this.EmailAddress + " , PassportNumber = " + this.PassportNumber;
        }

        //  public bool CheckProfile(string firstName, string lastName, string email)
        // {
        //  return this.FirstName == firstName && this.LastName == lastName && this.EmailAddress == email;
        // }


        public bool CheckProfile(string firstName, string lastName, string email = null)
        {
            if (email == null) { return this.FirstName == firstName && this.LastName == lastName; }
            else
            {
                return this.FirstName == firstName && this.LastName == lastName && this.EmailAddress == email;
            }
        }

        public virtual String PassengerType()
        {
            return " i m a passenger";
        }
    }

    
        
}
