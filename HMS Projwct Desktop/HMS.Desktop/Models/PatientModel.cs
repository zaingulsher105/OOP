namespace HMS.Desktop.Models
{
    /// <summary>
    /// Represents a patient record in the Hospital Management System.
    /// </summary>
    public class PatientModel
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Disease { get; set; }

        public PatientModel(string name, int age, string address, string phoneNumber, string disease)
        {
            Name = name;
            Age = age;
            Address = address;
            PhoneNumber = phoneNumber;
            Disease = disease;
        }

        public override string ToString()
        {
            return $"{Name},{Age},{Address},{PhoneNumber},{Disease}";
        }
    }
}
