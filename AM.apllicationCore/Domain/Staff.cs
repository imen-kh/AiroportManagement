using System;
using System.Collections.Generic;
using System.Text;

namespace AM.apllicationCore.Domain
{
    public class Staff : Passengers
    {
        public DateTime EmploymentDate { get; set; }
        public string Function { get; set; }
        public double Salary { get; set; }


        public override string ToString()
        {
            return base.ToString() + " , EmploymentDate = " + this.EmploymentDate + " , Function = " + this.Function + " , Salary = " + this.Salary;
        }

        public override string PassengerType()
        {
            return base.PassengerType() + " and i m a staff";
        }
    }
}
