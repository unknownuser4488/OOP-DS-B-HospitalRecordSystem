namespace HospitalRecordSystem.Models
{
    public class Appointment
    {
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public DateTime AppointmentDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Scheduled";
        public string Reason { get; set; } = "";

        // for display only
        public string PatientName { get; set; } = "";
        public string DoctorName { get; set; } = "";
    }
}