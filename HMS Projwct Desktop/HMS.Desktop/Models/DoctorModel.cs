namespace HMS.Desktop.Models
{
    /// <summary>
    /// Represents a doctor record in the Hospital Management System.
    /// </summary>
    public class DoctorModel
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Specialization { get; set; }

        public DoctorModel(string name, int age, string address, string phoneNumber, string specialization)
        {
            Name = name;
            Age = age;
            Address = address;
            PhoneNumber = phoneNumber;
            Specialization = specialization;
        }

        public override string ToString()
        {
            return $"{Name},{Age},{Address},{PhoneNumber},{Specialization}";
        }
    }
}
