using Microsoft.Data.SqlClient;

namespace HospitalRecordSystem.Repositories
{
    public class BillRow
    {
        public int BillID { get; set; }
        public string PatientName { get; set; } = "";
        public int AppointmentID { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = "";
        public string PaymentStatus { get; set; } = "";
    }

    public interface IBillRepository
    {
        List<BillRow> GetAll();
        List<(int ID, string Label)> GetAppointments();
        (decimal Fee, decimal Medicines, int PatientID) GetCharges(int appointmentId);
        void Add(int patientId, int appointmentId, decimal total, string method, string status);
        void SetStatus(int billId, string status);
                List<(string Name, decimal Price)> GetMedicineLines(int appointmentId); 
    }

    public class BillRepository : IBillRepository
    {
        private readonly string _conn;
        public BillRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection")!;
        }

        public List<BillRow> GetAll()
        {
            var list = new List<BillRow>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"SELECT b.BillID, p.FullName, b.AppointmentID, b.TotalAmount,
                        b.PaymentMethod, b.PaymentStatus
                    FROM Bills b JOIN Patients p ON b.PatientID = p.PatientID ORDER BY b.BillID DESC", con);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add(new BillRow
                    {
                        BillID = r.GetInt32(0),
                        PatientName = r.GetString(1),
                        AppointmentID = r.GetInt32(2),
                        TotalAmount = r.GetDecimal(3),
                        PaymentMethod = r.IsDBNull(4) ? "" : r.GetString(4),
                        PaymentStatus = r.IsDBNull(5) ? "" : r.GetString(5)
                    });
            }
            finally { con.Close(); }
            return list;
        }

        public List<(int ID, string Label)> GetAppointments()
        {
            var list = new List<(int, string)>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"SELECT a.AppointmentID, p.FullName, d.FullName
                    FROM Appointments a JOIN Patients p ON a.PatientID=p.PatientID
                    JOIN Doctors d ON a.DoctorID=d.DoctorID ORDER BY a.AppointmentID DESC", con);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((r.GetInt32(0), $"#{r.GetInt32(0)} - {r.GetString(1)} with {r.GetString(2)}"));
            }
            finally { con.Close(); }
            return list;
        }

        public (decimal Fee, decimal Medicines, int PatientID) GetCharges(int appointmentId)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"SELECT a.PatientID, ISNULL(d.ConsultationFee,0),
                        ISNULL((SELECT SUM(m.UnitPrice) FROM Prescriptions pr
                                JOIN Medicines m ON pr.MedicineID=m.MedicineID
                                WHERE pr.AppointmentID=a.AppointmentID),0)
                    FROM Appointments a JOIN Doctors d ON a.DoctorID=d.DoctorID
                    WHERE a.AppointmentID=@a", con);
                cmd.Parameters.AddWithValue("@a", appointmentId);
                using var r = cmd.ExecuteReader();
                if (r.Read()) return (r.GetDecimal(1), r.GetDecimal(2), r.GetInt32(0));
                return (0, 0, 0);
            }
            finally { con.Close(); }
        }

        public void Add(int patientId, int appointmentId, decimal total, string method, string status)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"INSERT INTO Bills
                    (PatientID, AppointmentID, TotalAmount, PaymentMethod, PaymentStatus)
                    VALUES (@p,@a,@t,@m,@s)", con);
                cmd.Parameters.AddWithValue("@p", patientId);
                cmd.Parameters.AddWithValue("@a", appointmentId);
                cmd.Parameters.AddWithValue("@t", total);
                cmd.Parameters.AddWithValue("@m", method);
                cmd.Parameters.AddWithValue("@s", status);
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }

        public void SetStatus(int billId, string status)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("UPDATE Bills SET PaymentStatus=@s WHERE BillID=@id", con);
                cmd.Parameters.AddWithValue("@s", status);
                cmd.Parameters.AddWithValue("@id", billId);
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }
             public List<(string Name, decimal Price)> GetMedicineLines(int appointmentId)
        {
            var list = new List<(string, decimal)>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"SELECT m.MedicineName, m.UnitPrice
                    FROM Prescriptions pr JOIN Medicines m ON pr.MedicineID=m.MedicineID
                    WHERE pr.AppointmentID=@a", con);
                cmd.Parameters.AddWithValue("@a", appointmentId);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add((r.GetString(0), r.GetDecimal(1)));
            }
            finally { con.Close(); }
            return list;
        }
}   }