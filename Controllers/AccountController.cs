using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using HospitalRecordSystem.Services;
using Microsoft.Extensions.Caching.Memory;

namespace HospitalRecordSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _config;
        private readonly EmailService _email;
        private readonly OtpService _otp;
        private readonly IMemoryCache _cache;

        public AccountController(IConfiguration config, EmailService email, OtpService otp, IMemoryCache cache)
        {
            _config = config;
            _email = email;
            _otp = otp;
            _cache = cache;
        }

        private SqlConnection GetConnection()
            => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        // ---------- REGISTER ----------
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(string fullName, string username, string email, string password, string role)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Please fill all fields.";
                return View();
            }

            if (role != "Admin" && role != "Doctor" && role != "Receptionist")
                role = "Receptionist";

            var otp = _otp.GenerateOtp();
            var otpHash = _otp.HashOtp(otp);
            var passHash = BCrypt.Net.BCrypt.HashPassword(password);

            using var con = GetConnection();
            con.Open();

            var check = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username=@u OR Email=@e", con);
            check.Parameters.AddWithValue("@u", username);
            check.Parameters.AddWithValue("@e", email);
            if ((int)check.ExecuteScalar() > 0)
            {
                ViewBag.Error = "Username or Email already exists.";
                return View();
            }

            var cmd = new SqlCommand(@"INSERT INTO Users
                (Username, PasswordHash, Role, FullName, Email, IsVerified, OtpHash, OtpExpiry, OtpAttempts)
                VALUES (@u, @p, @r, @f, @e, 0, @oh, @ox, 0)", con);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", passHash);
            cmd.Parameters.AddWithValue("@r", role);
            cmd.Parameters.AddWithValue("@f", fullName);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@oh", otpHash);
            cmd.Parameters.AddWithValue("@ox", DateTime.Now.AddMinutes(5));
            cmd.ExecuteNonQuery();

            try { _email.SendOtp(email, otp); }
            catch (Exception ex)
            {
                ViewBag.Error = "Could not send email: " + ex.Message;
                return View();
            }

            return RedirectToAction("VerifyOtp", new { email });
        }

        // ---------- VERIFY OTP ----------
        [HttpGet]
        public IActionResult VerifyOtp(string email)
        {
            ViewBag.Email = email;
            ViewBag.SecondsLeft = GetSecondsLeft(email);
            return View();
        }

        private int GetSecondsLeft(string email)
        {
            using var con = GetConnection();
            con.Open();
            var cmd = new SqlCommand("SELECT OtpExpiry FROM Users WHERE Email=@e", con);
            cmd.Parameters.AddWithValue("@e", email ?? "");
            var o = cmd.ExecuteScalar();
            if (o == null || o == DBNull.Value) return 0;
            var secs = (int)((DateTime)o - DateTime.Now).TotalSeconds;
            return secs < 0 ? 0 : secs;
        }

        [HttpPost]
        public IActionResult VerifyOtp(string email, string otp)
        {
            ViewBag.Email = email;
            ViewBag.SecondsLeft = GetSecondsLeft(email);
            using var con = GetConnection();
            con.Open();

            var cmd = new SqlCommand("SELECT UserID, OtpHash, OtpExpiry, OtpAttempts FROM Users WHERE Email=@e", con);
            cmd.Parameters.AddWithValue("@e", email);
            using var r = cmd.ExecuteReader();
            if (!r.Read())
            {
                ViewBag.Error = "User not found.";
                return View();
            }

            int userId = r.GetInt32(0);
            string? hash = r.IsDBNull(1) ? null : r.GetString(1);
            DateTime? expiry = r.IsDBNull(2) ? null : r.GetDateTime(2);
            int attempts = r.GetInt32(3);
            r.Close();

            if (attempts >= 5)
            {
                ViewBag.Error = "Too many attempts. Please resend OTP.";
                return View();
            }
            if (hash == null || expiry == null || expiry < DateTime.Now)
            {
                ViewBag.Error = "OTP expired. Please resend OTP.";
                return View();
            }

            if (!_otp.VerifyOtp(otp, hash))
            {
                var upd = new SqlCommand("UPDATE Users SET OtpAttempts = OtpAttempts + 1 WHERE UserID=@id", con);
                upd.Parameters.AddWithValue("@id", userId);
                upd.ExecuteNonQuery();
                ViewBag.Error = "Wrong OTP.";
                return View();
            }

            var ok = new SqlCommand("UPDATE Users SET IsVerified=1, OtpHash=NULL, OtpExpiry=NULL, OtpAttempts=0 WHERE UserID=@id", con);
            ok.Parameters.AddWithValue("@id", userId);
            ok.ExecuteNonQuery();

            TempData["Success"] = "Email verified! Please login.";
            return RedirectToAction("Login");
        }

        // ---------- RESEND OTP ----------
        [HttpPost]
        public IActionResult ResendOtp(string email)
        {
            var otp = _otp.GenerateOtp();
            var hash = _otp.HashOtp(otp);

            using var con = GetConnection();
            con.Open();
            var cmd = new SqlCommand("UPDATE Users SET OtpHash=@h, OtpExpiry=@x, OtpAttempts=0 WHERE Email=@e AND IsVerified=0", con);
            cmd.Parameters.AddWithValue("@h", hash);
            cmd.Parameters.AddWithValue("@x", DateTime.Now.AddMinutes(5));
            cmd.Parameters.AddWithValue("@e", email);
            cmd.ExecuteNonQuery();

            try { _email.SendOtp(email, otp); }
            catch (Exception ex) { TempData["Error"] = "Could not send email: " + ex.Message; }

            return RedirectToAction("VerifyOtp", new { email });
        }

        // ---------- LOGIN ----------
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            string key = "fail_" + (username ?? "").ToLower();
            string lockKey = "lock_" + (username ?? "").ToLower();

            // blocked?
            if (_cache.TryGetValue(lockKey, out DateTime until) && until > DateTime.Now)
            {
                var left = (int)(until - DateTime.Now).TotalSeconds;
                ViewBag.Error = $"Too many failed attempts. Try again in {left / 60}:{(left % 60):D2} minutes.";
                return View();
            }

            using var con = GetConnection();
            con.Open();

            var cmd = new SqlCommand("SELECT UserID, PasswordHash, Role, FullName, IsVerified, Email FROM Users WHERE Username=@u", con);
            cmd.Parameters.AddWithValue("@u", username ?? "");
            using var r = cmd.ExecuteReader();

            if (!r.Read() || !BCrypt.Net.BCrypt.Verify(password ?? "", r.GetString(1)))
            {
                int fails = _cache.TryGetValue(key, out int f) ? f + 1 : 1;
                if (fails >= 5)
                {
                    _cache.Set(lockKey, DateTime.Now.AddMinutes(5), TimeSpan.FromMinutes(5));
                    _cache.Remove(key);
                    ViewBag.Error = "Too many failed attempts. Blocked for 5 minutes.";
                }
                else
                {
                    _cache.Set(key, fails, TimeSpan.FromMinutes(5));
                    ViewBag.Error = $"Invalid username or password. Attempts left: {5 - fails}";
                }
                return View();
            }

            // success: clear failure counter
            _cache.Remove(key);

            if (!r.GetBoolean(4))
            {
                var email = r.IsDBNull(5) ? "" : r.GetString(5);
                return RedirectToAction("VerifyOtp", new { email });
            }

            // password is correct and email is verified: send a second OTP (two-step login)
            int userId = r.GetInt32(0);
            string userEmail = r.IsDBNull(5) ? "" : r.GetString(5);
            r.Close();

            var loginOtp = _otp.GenerateOtp();
            var setOtp = new SqlCommand("UPDATE Users SET OtpHash=@h, OtpExpiry=@x, OtpAttempts=0 WHERE UserID=@id", con);
            setOtp.Parameters.AddWithValue("@h", _otp.HashOtp(loginOtp));
            setOtp.Parameters.AddWithValue("@x", DateTime.Now.AddMinutes(5));
            setOtp.Parameters.AddWithValue("@id", userId);
            setOtp.ExecuteNonQuery();

            try { _email.SendOtp(userEmail, loginOtp); }
            catch (Exception ex)
            {
                ViewBag.Error = "Could not send email: " + ex.Message;
                return View();
            }

            HttpContext.Session.SetInt32("PendingUserId", userId);
            return RedirectToAction("LoginOtp");
        }

        // ---------- LOGIN OTP (second step of login) ----------
        [HttpGet]
        public IActionResult LoginOtp()
        {
            if (HttpContext.Session.GetInt32("PendingUserId") == null)
                return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        public IActionResult LoginOtp(string otp)
        {
            var pendingId = HttpContext.Session.GetInt32("PendingUserId");
            if (pendingId == null)
                return RedirectToAction("Login");
            int userId = pendingId.Value;

            using var con = GetConnection();
            con.Open();

            var cmd = new SqlCommand("SELECT OtpHash, OtpExpiry, OtpAttempts, Role, FullName FROM Users WHERE UserID=@id", con);
            cmd.Parameters.AddWithValue("@id", userId);
            using var r = cmd.ExecuteReader();
            if (!r.Read())
                return RedirectToAction("Login");

            string? hash = r.IsDBNull(0) ? null : r.GetString(0);
            DateTime? expiry = r.IsDBNull(1) ? null : r.GetDateTime(1);
            int attempts = r.GetInt32(2);
            string role = r.GetString(3);
            string fullName = r.GetString(4);
            r.Close();

            if (attempts >= 5)
            {
                ViewBag.Error = "Too many attempts. Please resend OTP.";
                return View();
            }
            if (hash == null || expiry == null || expiry < DateTime.Now)
            {
                ViewBag.Error = "OTP expired. Please resend OTP.";
                return View();
            }
            if (!_otp.VerifyOtp(otp ?? "", hash))
            {
                var upd = new SqlCommand("UPDATE Users SET OtpAttempts = OtpAttempts + 1 WHERE UserID=@id", con);
                upd.Parameters.AddWithValue("@id", userId);
                upd.ExecuteNonQuery();
                ViewBag.Error = "Wrong OTP.";
                return View();
            }

            var ok = new SqlCommand("UPDATE Users SET OtpHash=NULL, OtpExpiry=NULL, OtpAttempts=0 WHERE UserID=@id", con);
            ok.Parameters.AddWithValue("@id", userId);
            ok.ExecuteNonQuery();

            HttpContext.Session.Remove("PendingUserId");
            HttpContext.Session.SetInt32("UserId", userId);
            HttpContext.Session.SetString("Role", role);
            HttpContext.Session.SetString("FullName", fullName);
            return RedirectToAction("Dashboard", "Home");
        }

        [HttpPost]
        public IActionResult ResendLoginOtp()
        {
            var pendingId = HttpContext.Session.GetInt32("PendingUserId");
            if (pendingId == null)
                return RedirectToAction("Login");

            using var con = GetConnection();
            con.Open();

            var get = new SqlCommand("SELECT Email FROM Users WHERE UserID=@id", con);
            get.Parameters.AddWithValue("@id", pendingId.Value);
            var email = get.ExecuteScalar() as string ?? "";

            var otp = _otp.GenerateOtp();
            var upd = new SqlCommand("UPDATE Users SET OtpHash=@h, OtpExpiry=@x, OtpAttempts=0 WHERE UserID=@id", con);
            upd.Parameters.AddWithValue("@h", _otp.HashOtp(otp));
            upd.Parameters.AddWithValue("@x", DateTime.Now.AddMinutes(5));
            upd.Parameters.AddWithValue("@id", pendingId.Value);
            upd.ExecuteNonQuery();

            try { _email.SendOtp(email, otp); }
            catch (Exception ex) { TempData["Error"] = "Could not send email: " + ex.Message; }

            return RedirectToAction("LoginOtp");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}