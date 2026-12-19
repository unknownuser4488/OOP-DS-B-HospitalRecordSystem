using Microsoft.Data.SqlClient;
using HospitalRecordSystem.Models;

namespace HospitalRecordSystem.Repositories
{
    // ABSTRACTION
    public interface IDoctorRepository
    {
        List<DoctorInfo> GetAll();
        DoctorInfo? GetById(int id);
        void Add(DoctorInfo d);
        void Update(DoctorInfo d);
        void Delete(int id);
        List<(int UserID, string Name)> GetUsers();
    }

    public class DoctorRepository : IDoctorRepository
    {
        private readonly string _conn;
        public DoctorRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection")!;
        }

        private static string S(SqlDataReader r, string col)
            => r.IsDBNull(r.GetOrdinal(col)) ? "" : r.GetString(r.GetOrdinal(col));

        private static DoctorInfo Map(SqlDataReader r) => new DoctorInfo
        {
            DoctorID = r.GetInt32(r.GetOrdinal("DoctorID")),
            UserID = r.GetInt32(r.GetOrdinal("UserID")),
            FullName = S(r, "FullName"),
            Email = S(r, "Email"),
            Phone = S(r, "Phone"),
            Specialization = S(r, "Specialization"),
            Qualification = S(r, "Qualification"),
            AvailableDays = S(r, "AvailableDays"),
            ConsultationFee = r.IsDBNull(r.GetOrdinal("ConsultationFee")) ? 0 : r.GetDecimal(r.GetOrdinal("ConsultationFee"))
        };

        public List<DoctorInfo> GetAll()
        {
            var list = new List<DoctorInfo>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("SELECT * FROM Doctors ORDER BY DoctorID DESC", con);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add(Map(r));
            }
            finally { con.Close(); }
            return list;
        }

        public DoctorInfo? GetById(int id)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("SELECT * FROM Doctors WHERE DoctorID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                using var r = cmd.ExecuteReader();
                return r.Read() ? Map(r) : null;
            }
            finally { con.Close(); }
        }

        public void Add(DoctorInfo d)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"INSERT INTO Doctors
                    (FullName, Email, Phone, Specialization, Qualification, AvailableDays, ConsultationFee, UserID)
                    VALUES (@n,@e,@p,@s,@q,@d,@f,@u)", con);
                Fill(cmd, d);
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }

        public void Update(DoctorInfo d)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"UPDATE Doctors SET FullName=@n, Email=@e, Phone=@p,
                    Specialization=@s, Qualification=@q, AvailableDays=@d, ConsultationFee=@f, UserID=@u
                    WHERE DoctorID=@id", con);
                Fill(cmd, d);
                cmd.Parameters.AddWithValue("@id", d.DoctorID);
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
                var cmd = new SqlCommand("DELETE FROM Doctors WHERE DoctorID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }

        public List<(int UserID, string Name)> GetUsers()
        {
            var list = new List<(int, string)>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("SELECT UserID, FullName FROM Users ORDER BY FullName", con);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add((r.GetInt32(0), r.GetString(1)));
            }
            finally { con.Close(); }
            return list;
        }

        private static void Fill(SqlCommand cmd, DoctorInfo d)
        {
            cmd.Parameters.AddWithValue("@n", d.FullName);
            cmd.Parameters.AddWithValue("@e", d.Email ?? "");
            cmd.Parameters.AddWithValue("@p", d.Phone ?? "");
            cmd.Parameters.AddWithValue("@s", d.Specialization ?? "");
            cmd.Parameters.AddWithValue("@q", d.Qualification ?? "");
            cmd.Parameters.AddWithValue("@d", d.AvailableDays ?? "");
            cmd.Parameters.AddWithValue("@f", d.ConsultationFee);
            cmd.Parameters.AddWithValue("@u", d.UserID);
        }
    }
}