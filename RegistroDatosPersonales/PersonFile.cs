namespace RegistroDatosPersonales
{
    internal class PersonFile
    {
        private string _fileName = "personal-data.csv";

        public void Save(Person person)
        {
            string line = person.GetDataAsCsv();

            File.AppendAllText(_fileName, line);
        }
    }
}
