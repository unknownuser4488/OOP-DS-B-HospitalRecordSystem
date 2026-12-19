namespace HospitalRecordSystem.Models
{
    public class DoctorInfo
    {
        private decimal _fee;

        public int DoctorID { get; set; }
        public int UserID { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Specialization { get; set; } = "";
        public string Qualification { get; set; } = "";
        public string AvailableDays { get; set; } = "";

        // ENCAPSULATION: fee must be positive
        public decimal ConsultationFee
        {
            get => _fee;
            set
            {
                if (value < 0) throw new ArgumentException("Fee cannot be negative.");
                _fee = value;
            }
        }
    }
}