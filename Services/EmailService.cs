using System.Net;
using System.Net.Mail;

namespace HospitalRecordSystem.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        public EmailService(IConfiguration config) { _config = config; }

        public void SendOtp(string toEmail, string otp)
        {
            var host = _config["Email:Host"];
            var port = int.Parse(_config["Email:Port"]!);
            var user = _config["Email:Username"];
            var pass = _config["Email:Password"];

            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(user, pass),
                EnableSsl = true
            };
            var msg = new MailMessage(user!, toEmail)
            {
                Subject = "Hospital Record System - OTP",
                Body = $"Your verification code is: {otp}\nIt expires in 5 minutes."
            };
            client.Send(msg);
        }
    }
}