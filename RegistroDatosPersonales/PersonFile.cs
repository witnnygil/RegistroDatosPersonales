using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroDatosPersonales
{
    internal class PersonFile
    {
        private string _name = "personal-data.csv";

        public void Save(Person person)
        {
            File.WriteAllText(_name, person.GetData());
        }
    }
}
