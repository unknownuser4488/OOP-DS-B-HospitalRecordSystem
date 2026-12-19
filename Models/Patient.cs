namespace HospitalRecordSystem.Models
{
    public class Patient
    {
        // ENCAPSULATION: private fields, validated public properties
        private string _fullName = "";
        private int _age;
        private string _phone = "";

        public int PatientID { get; set; }
        public Patient() { }

public Patient(string fullName, int age, string phone, string gender)
{
    FullName = fullName;
    Age = age;
    Phone = phone;
    Gender = gender;
}

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty.");
                _fullName = value.Trim();
            }
        }

        public int Age
        {
            get => _age;
            set
            {
                if (value < 0 || value > 120)
                    throw new ArgumentException("Age must be between 0 and 120.");
                _age = value;
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 10)
                    throw new ArgumentException("Phone number is invalid.");
                _phone = value.Trim();
            }
        }

        public string Gender { get; set; } = "";
        public string BloodGroup { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public DateTime? DateOfBirth { get; set; }
    }
}