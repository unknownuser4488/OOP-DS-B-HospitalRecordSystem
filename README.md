# Hospital Record System

**UET Lahore, Institute of Data Science (BS Data Science)**
Course: Object Oriented Programming (OOP) and Database Systems
Advised by: Miss Naseeb and Sir Usama

## Team
- Muhammad Abdullah Bin Shahbaz (2026(S)DS-99) Team Leader
- Faheem Ghafoor (2026(S)DS-85)
- Junaid Asghar (2026(S)DS-72)

## About
A modular hospital management system built with C# OOP and a normalized SQL Server database (HospitalRecordDB). It is implemented as an ASP.NET Core MVC web application using ADO.NET.

## Features (Modules)
1. **Security and Roles:** Register, Email OTP verification (6 digits, 5 minute expiry, resend, limited attempts), Login, role based dashboard (Admin, Doctor, Receptionist), 5 minute block after 5 failed logins. Passwords and OTPs are stored as BCrypt hashes.
2. **Patient Management:** Add, search, update, delete.
3. **Doctors and Appointments:** Doctor profiles; booking with status Scheduled, Completed, Canceled.
4. **Pharmacy and Prescriptions:** Medicine stock and prices; prescriptions deduct stock automatically inside a SQL transaction; low stock alert.
5. **Billing:** Consultation fee plus medicines, tax percent, Cash or Insurance.
6. **Data Access Layer:** Repository classes with interfaces, parameterized queries, try/finally.
7. **Reports:** Daily appointments, billing statements, revenue summary, low stock alert.

## OOP Concepts
| Principle | Where |
|---|---|
| Encapsulation | `Patient`, `Medicine`, `DoctorInfo` (private fields, validated properties) |
| Inheritance | `User` base class with `Admin`, `Doctor`, `Receptionist` |
| Polymorphism | `GetDashboardMenu()`; `CashBilling` and `InsuranceBilling` override `CalculateFinalAmount()` |
| Abstraction | Abstract classes `User`, `Billing`; repository interfaces |

## Technologies
C#, ASP.NET Core MVC, SQL Server, ADO.NET, Razor, HTML/CSS (Bootstrap), BCrypt, SMTP (Gmail).

## Database
Seven tables: Users, Patients, Doctors, Appointments, Medicines, Prescriptions, Bills.
Run `HospitalRecordDB.sql` in SQL Server Management Studio to create them.

## How to Run
1. Create the database `HospitalRecordDB` in SSMS and run `HospitalRecordDB.sql`.
2. In `appsettings.json`, set your SQL Server name in `DefaultConnection`.
3. In `appsettings.json`, set `Email:Username` and `Email:Password` (Gmail App Password) for OTP emails.
4. Run:
   ```
   dotnet build
   dotnet run
   ```
5. Open `http://localhost:5241/Account/Register`.