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
        public Appointment() { }

public Appointment(int patientId, int doctorId, DateTime date, string reason)
{
    PatientID = patientId;
    DoctorID = doctorId;
    AppointmentDate = date;
    Reason = reason;
}

// AGGREGATION: an appointment refers to its patient and doctor
public Patient? PatientRecord { get; set; }
public DoctorInfo? DoctorRecord { get; set; }

        // for display only
        public string PatientName { get; set; } = "";
        public string DoctorName { get; set; } = "";
    }
}