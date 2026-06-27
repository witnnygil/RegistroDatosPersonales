using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RegistroDatosPersonales
{
    internal class Person
    {
        public string Sex { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string IdentificationNumber { get; set; }
        public string CivilStatus { get; set; }

        public Person(string sex, string firstName, string lastName, int age, string identicationNumber, string civilStatus)
        {
            Sex = sex;
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            IdentificationNumber = identicationNumber;
            CivilStatus = civilStatus;
        }

        public string GetData()
        {
            return Sex + "," + FirstName + "," + LastName + "," + Age + "," + IdentificationNumber + "," + CivilStatus;
        }
    }
}
