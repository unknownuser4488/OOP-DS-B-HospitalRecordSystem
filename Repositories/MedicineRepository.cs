using Microsoft.Data.SqlClient;
using HospitalRecordSystem.Models;

namespace HospitalRecordSystem.Repositories
{
    // ABSTRACTION
    public interface IMedicineRepository
    {
        List<Medicine> GetAll();
        Medicine? GetById(int id);
        void Add(Medicine m);
        void Update(Medicine m);
        void Delete(int id);
    }

    public class MedicineRepository : IMedicineRepository
    {
        private readonly string _conn;
        public MedicineRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection")!;
        }

        private static Medicine Map(SqlDataReader r) => new Medicine
        {
            MedicineID = r.GetInt32(r.GetOrdinal("MedicineID")),
            MedicineName = r.GetString(r.GetOrdinal("MedicineName")),
            UnitPrice = r.IsDBNull(r.GetOrdinal("UnitPrice")) ? 0 : r.GetDecimal(r.GetOrdinal("UnitPrice")),
            StockQuantity = r.IsDBNull(r.GetOrdinal("StockQuantity")) ? 0 : r.GetInt32(r.GetOrdinal("StockQuantity"))
        };

        public List<Medicine> GetAll()
        {
            var list = new List<Medicine>();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("SELECT * FROM Medicines ORDER BY MedicineName", con);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add(Map(r));
            }
            finally { con.Close(); }
            return list;
        }

        public Medicine? GetById(int id)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand("SELECT * FROM Medicines WHERE MedicineID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                using var r = cmd.ExecuteReader();
                return r.Read() ? Map(r) : null;
            }
            finally { con.Close(); }
        }

        public void Add(Medicine m)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Medicines (MedicineName, UnitPrice, StockQuantity) VALUES (@n,@p,@s)", con);
                Fill(cmd, m);
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }

        public void Update(Medicine m)
        {
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();
                var cmd = new SqlCommand(
                    "UPDATE Medicines SET MedicineName=@n, UnitPrice=@p, StockQuantity=@s WHERE MedicineID=@id", con);
                Fill(cmd, m);
                cmd.Parameters.AddWithValue("@id", m.MedicineID);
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
                var cmd = new SqlCommand("DELETE FROM Medicines WHERE MedicineID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            finally { con.Close(); }
        }

        private static void Fill(SqlCommand cmd, Medicine m)
        {
            cmd.Parameters.AddWithValue("@n", m.MedicineName);
            cmd.Parameters.AddWithValue("@p", m.UnitPrice);
            cmd.Parameters.AddWithValue("@s", m.StockQuantity);
        }
    }
}