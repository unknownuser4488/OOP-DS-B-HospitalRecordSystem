using Microsoft.Data.SqlClient;
using HospitalRecordSystem.Models;

namespace HospitalRecordSystem.Repositories
{
    public interface IPrescriptionRepository
    {
        List<Prescription> GetByAppointment(int appointmentId);
        string? AddAndDeductStock(Prescription p);
        List<(int ID, string Label)> GetAppointments();
        List<(int ID, string Name, int Stock)> GetMedicines();
    }

    public class PrescriptionRepository : IPrescriptionRepository
    {
        private readonly string _conn;
        public PrescriptionRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection")!;
        }

        public List<Prescription> GetByAppointment(int appointmentId)
        {
            var list = new List<Prescription>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"SELECT pr.PrescriptionID, pr.AppointmentID, pr.MedicineID, pr.Dosage,
                        m.MedicineName, m.UnitPrice
                    FROM Prescriptions pr JOIN Medicines m ON pr.MedicineID = m.MedicineID
                    WHERE pr.AppointmentID=@a", con);
                cmd.Parameters.AddWithValue("@a", appointmentId);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add(new Prescription
                    {
                        PrescriptionID = r.GetInt32(0),
                        AppointmentID = r.GetInt32(1),
                        MedicineID = r.GetInt32(2),
                        Dosage = r.IsDBNull(3) ? "" : r.GetString(3),
                        MedicineName = r.GetString(4),
                        UnitPrice = r.GetDecimal(5)
                    });
            }
            finally { con.Close(); }
            return list;
        }

        // TRANSACTION: insert prescription + reduce stock together
        // returns error message or null if success
        public string? AddAndDeductStock(Prescription p)
        {
            using var con = new SqlConnection(_conn);
            con.Open();
            using var tx = con.BeginTransaction();
            try
            {
                const int unitsUsed = 1; // each prescription line uses 1 unit (the bill also counts 1 unit per line)
                var upd = new SqlCommand(
                    "UPDATE Medicines SET StockQuantity = StockQuantity - @q WHERE MedicineID=@m AND StockQuantity >= @q", con, tx);
                upd.Parameters.AddWithValue("@q", unitsUsed);
                upd.Parameters.AddWithValue("@m", p.MedicineID);
                if (upd.ExecuteNonQuery() == 0)
                {
                    tx.Rollback();
                    return "Not enough stock for this medicine.";
                }

                var ins = new SqlCommand(
                    "INSERT INTO Prescriptions (AppointmentID, MedicineID, Dosage) VALUES (@a,@m,@d)", con, tx);
                ins.Parameters.AddWithValue("@a", p.AppointmentID);
                ins.Parameters.AddWithValue("@m", p.MedicineID);
                ins.Parameters.AddWithValue("@d", p.Dosage ?? "");
                ins.ExecuteNonQuery();

                tx.Commit();
                return null;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
            finally { con.Close(); }
        }

        public List<(int ID, string Label)> GetAppointments()
        {
            var list = new List<(int, string)>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"SELECT a.AppointmentID, p.FullName, d.FullName, a.AppointmentDate
                    FROM Appointments a JOIN Patients p ON a.PatientID=p.PatientID
                    JOIN Doctors d ON a.DoctorID=d.DoctorID ORDER BY a.AppointmentDate DESC", con);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((r.GetInt32(0),
                        $"#{r.GetInt32(0)} - {r.GetString(1)} with {r.GetString(2)} ({r.GetDateTime(3):dd MMM yyyy})"));
            }
            finally { con.Close(); }
            return list;
        }

        public List<(int ID, string Name, int Stock)> GetMedicines()
        {
            var list = new List<(int, string, int)>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("SELECT MedicineID, MedicineName, StockQuantity FROM Medicines ORDER BY MedicineName", con);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add((r.GetInt32(0), r.GetString(1), r.GetInt32(2)));
            }
            finally { con.Close(); }
            return list;
        }
    }
}