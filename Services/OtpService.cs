using System.Security.Cryptography;

namespace HospitalRecordSystem.Services
{
    public class OtpService
    {
        public string GenerateOtp()
        {
            return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        }

        public string HashOtp(string otp) => BCrypt.Net.BCrypt.HashPassword(otp);

        public bool VerifyOtp(string otp, string hash) => BCrypt.Net.BCrypt.Verify(otp, hash);
    }
}