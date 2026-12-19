namespace HospitalRecordSystem.Models
{
    public class Prescription
    {
        public int PrescriptionID { get; set; }
        public int AppointmentID { get; set; }
        public int MedicineID { get; set; }
        public string Dosage { get; set; } = "";
        public int Quantity { get; set; } = 1;

        // display only
        public string MedicineName { get; set; } = "";
        public decimal UnitPrice { get; set; }
    }
}