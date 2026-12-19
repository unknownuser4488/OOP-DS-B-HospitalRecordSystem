namespace HospitalRecordSystem.Models
{
    // ABSTRACTION: base class cannot be created directly
    public abstract class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; protected set; } = "";

        // POLYMORPHISM: each role shows a different menu
        public abstract string GetDashboardMenu();
    }

    // INHERITANCE: derived classes
    public class Admin : User
    {
        public Admin() { Role = "Admin"; }
        public override string GetDashboardMenu()
            => "Manage Users | Patients | Doctors | Appointments | Medicines | Billing | Reports";
    }

    public class Doctor : User
    {
        public Doctor() { Role = "Doctor"; }
        public override string GetDashboardMenu()
            => "My Appointments | Patient History | Write Prescription";
    }

    public class Receptionist : User
    {
        public Receptionist() { Role = "Receptionist"; }
        public override string GetDashboardMenu()
            => "Register Patient | Book Appointment | Billing";
    }
}