using Microsoft.Data.SqlClient;
using HospitalRecordSystem.Models;

namespace HospitalRecordSystem.Repositories
{
    // ABSTRACTION
    public interface IAppointmentRepository
    {
        List<Appointment> GetAll();
        Appointment? GetById(int id);
        void Add(Appointment a);
        void UpdateStatus(int id, string status);
        void Delete(int id);
        List<(int ID, string Name)> GetPatients();
        List<(int ID, string Name)> GetDoctors();
    }

    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly string _conn;
        public AppointmentRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection")!;
        }

        private static string S(SqlDataReader r, string col)
            => r.IsDBNull(r.GetOrdinal(col)) ? "" : r.GetString(r.GetOrdinal(col));

        private static Appointment Map(SqlDataReader r) => new Appointment
        {
            AppointmentID = r.GetInt32(r.GetOrdinal("AppointmentID")),
            PatientID = r.GetInt32(r.GetOrdinal("PatientID")),
            DoctorID = r.GetInt32(r.GetOrdinal("DoctorID")),
            AppointmentDate = r.GetDateTime(r.GetOrdinal("AppointmentDate")),
            Status = S(r, "Status"),
            Reason = S(r, "Reason"),
            PatientName = S(r, "PatientName"),
            DoctorName = S(r, "DoctorName")
        };

        private const string SelectSql = @"
            SELECT a.*, p.FullName AS PatientName, d.FullName AS DoctorName
            FROM Appointments a
            JOIN Patients p ON a.PatientID = p.PatientID
            JOIN Doctors d ON a.DoctorID = d.DoctorID";

        public List<Appointment> GetAll()
        {
            var list = new List<Appointment>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(SelectSql + " ORDER BY a.AppointmentDate DESC", con);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add(Map(r));
            }
            finally { con.Close(); }
            return list;
        }

        public Appointment? GetById(int id)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(SelectSql + " WHERE a.AppointmentID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                using var r = cmd.ExecuteReader();
                return r.Read() ? Map(r) : null;
            }
            finally { con.Close(); }
        }

        public void Add(Appointment a)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"INSERT INTO Appointments
                    (PatientID, DoctorID, AppointmentDate, Status, Reason)
                    VALUES (@p,@d,@dt,@s,@r)", con);
                cmd.Parameters.AddWithValue("@p", a.PatientID);
                cmd.Parameters.AddWithValue("@d", a.DoctorID);
                cmd.Parameters.AddWithValue("@dt", a.AppointmentDate);
                cmd.Parameters.AddWithValue("@s", a.Status);
                cmd.Parameters.AddWithValue("@r", a.Reason ?? "");
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }

        public void UpdateStatus(int id, string status)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("UPDATE Appointments SET Status=@s WHERE AppointmentID=@id", con);
                cmd.Parameters.AddWithValue("@s", status);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }

        public void Delete(int id)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("DELETE FROM Appointments WHERE AppointmentID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }

        public List<(int ID, string Name)> GetPatients()
        {
            var list = new List<(int, string)>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("SELECT PatientID, FullName FROM Patients ORDER BY FullName", con);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add((r.GetInt32(0), r.GetString(1)));
            }
            finally { con.Close(); }
            return list;
        }

        public List<(int ID, string Name)> GetDoctors()
        {
            var list = new List<(int, string)>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("SELECT DoctorID, FullName FROM Doctors ORDER BY FullName", con);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add((r.GetInt32(0), r.GetString(1)));
            }
            finally { con.Close(); }
            return list;
        }
    }
}