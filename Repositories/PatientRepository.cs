using Microsoft.Data.SqlClient;
using HospitalRecordSystem.Models;

namespace HospitalRecordSystem.Repositories
{
    // ABSTRACTION: interface hides how data is stored
    public interface IPatientRepository
    {
        List<Patient> GetAll(string? search = null);
        Patient? GetById(int id);
        void Add(Patient p);
        void Update(Patient p);
        void Delete(int id);
    }

    public class PatientRepository : IPatientRepository
    {
        private readonly string _conn;
        public PatientRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection")!;
        }

        private static Patient Map(SqlDataReader r) => new Patient
        {
            PatientID = r.GetInt32(r.GetOrdinal("PatientID")),
            FullName = r.GetString(r.GetOrdinal("FullName")),
            Age = r.IsDBNull(r.GetOrdinal("Age")) ? 0 : r.GetInt32(r.GetOrdinal("Age")),
            Phone = r.IsDBNull(r.GetOrdinal("Phone")) ? "0000000000" : r.GetString(r.GetOrdinal("Phone")),
            Gender = r.IsDBNull(r.GetOrdinal("Gender")) ? "" : r.GetString(r.GetOrdinal("Gender")),
            BloodGroup = r.IsDBNull(r.GetOrdinal("BloodGroup")) ? "" : r.GetString(r.GetOrdinal("BloodGroup")),
            Email = r.IsDBNull(r.GetOrdinal("Email")) ? "" : r.GetString(r.GetOrdinal("Email")),
            Address = r.IsDBNull(r.GetOrdinal("Address")) ? "" : r.GetString(r.GetOrdinal("Address"))
        };

        public List<Patient> GetAll(string? search = null)
        {
            var list = new List<Patient>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(
                    "SELECT * FROM Patients WHERE @s IS NULL OR FullName LIKE '%' + @s + '%' OR Phone LIKE '%' + @s + '%' ORDER BY PatientID DESC", con);
                cmd.Parameters.AddWithValue("@s", string.IsNullOrWhiteSpace(search) ? DBNull.Value : search);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add(Map(r));
            }
            finally { con.Close(); }
            return list;
        }

        public Patient? GetById(int id)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("SELECT * FROM Patients WHERE PatientID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                using var r = cmd.ExecuteReader();
                return r.Read() ? Map(r) : null;
            }
            finally { con.Close(); }
        }

        public void Add(Patient p)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"INSERT INTO Patients
                    (FullName, Email, Phone, Gender, Address, Age, BloodGroup)
                    VALUES (@n,@e,@p,@g,@a,@age,@b)", con);
                Fill(cmd, p);
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }

        public void Update(Patient p)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(@"UPDATE Patients SET FullName=@n, Email=@e, Phone=@p,
                    Gender=@g, Address=@a, Age=@age, BloodGroup=@b WHERE PatientID=@id", con);
                Fill(cmd, p);
                cmd.Parameters.AddWithValue("@id", p.PatientID);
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
                var cmd = new SqlCommand("DELETE FROM Patients WHERE PatientID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }

                private static void Fill(SqlCommand cmd, Patient p)
        {
            cmd.Parameters.AddWithValue("@n", p.FullName);
            cmd.Parameters.AddWithValue("@e", p.Email ?? "");
            cmd.Parameters.AddWithValue("@p", p.Phone);
            cmd.Parameters.AddWithValue("@g", p.Gender ?? "");
            cmd.Parameters.AddWithValue("@a", p.Address ?? "");
            cmd.Parameters.AddWithValue("@age", p.Age);
            cmd.Parameters.AddWithValue("@b", (object?)p.BloodGroup ?? DBNull.Value);
        }
    }
} 