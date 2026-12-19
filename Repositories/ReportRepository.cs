using Microsoft.Data.SqlClient;

namespace HospitalRecordSystem.Repositories
{
    public class ReportData
    {
        public List<(string Patient, string Doctor, DateTime Date, string Status)> Appointments { get; set; } = new();
        public List<(int BillID, string Patient, decimal Total, string Method, string Status)> Bills { get; set; } = new();
        public int TotalBills { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal PaidRevenue { get; set; }
        public decimal PendingRevenue { get; set; }
        public List<(string Name, int Stock)> LowStock { get; set; } = new();
    }

    public interface IReportRepository
    {
        ReportData Build(DateTime day);
    }

    public class ReportRepository : IReportRepository
    {
        private readonly string _conn;
        public ReportRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection")!;
        }

        public ReportData Build(DateTime day)
        {
            var d = new ReportData();
            using var con = new SqlConnection(_conn);
            try
            {
                con.Open();

                // 1. Daily appointments (JOIN)
                var c1 = new SqlCommand(@"SELECT p.FullName, dr.FullName, a.AppointmentDate, a.Status
                    FROM Appointments a
                    JOIN Patients p ON a.PatientID=p.PatientID
                    JOIN Doctors dr ON a.DoctorID=dr.DoctorID
                    WHERE CAST(a.AppointmentDate AS DATE) = @d
                    ORDER BY a.AppointmentDate", con);
                c1.Parameters.AddWithValue("@d", day.Date);
                using (var r = c1.ExecuteReader())
                    while (r.Read())
                        d.Appointments.Add((r.GetString(0), r.GetString(1), r.GetDateTime(2), r.IsDBNull(3) ? "" : r.GetString(3)));

                // 2. Billing statements (JOIN)
                var c2 = new SqlCommand(@"SELECT b.BillID, p.FullName, b.TotalAmount, b.PaymentMethod, b.PaymentStatus
                    FROM Bills b JOIN Patients p ON b.PatientID=p.PatientID ORDER BY b.BillID DESC", con);
                using (var r = c2.ExecuteReader())
                    while (r.Read())
                        d.Bills.Add((r.GetInt32(0), r.GetString(1), r.GetDecimal(2),
                            r.IsDBNull(3) ? "" : r.GetString(3), r.IsDBNull(4) ? "" : r.GetString(4)));

                // 3. Revenue summary (COUNT, SUM)
                var c3 = new SqlCommand(@"SELECT COUNT(*), ISNULL(SUM(TotalAmount),0),
                        ISNULL(SUM(CASE WHEN PaymentStatus='Paid' THEN TotalAmount END),0),
                        ISNULL(SUM(CASE WHEN PaymentStatus<>'Paid' THEN TotalAmount END),0)
                    FROM Bills", con);
                using (var r = c3.ExecuteReader())
                    if (r.Read())
                    {
                        d.TotalBills = r.GetInt32(0);
                        d.TotalRevenue = r.GetDecimal(1);
                        d.PaidRevenue = r.GetDecimal(2);
                        d.PendingRevenue = r.GetDecimal(3);
                    }

                // 4. Low stock
                var c4 = new SqlCommand("SELECT MedicineName, StockQuantity FROM Medicines WHERE StockQuantity < 10 ORDER BY StockQuantity", con);
                using (var r = c4.ExecuteReader())
                    while (r.Read()) d.LowStock.Add((r.GetString(0), r.GetInt32(1)));
            }
            finally { con.Close(); }
            return d;
        }
    }
}