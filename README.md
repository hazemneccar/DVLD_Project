# 🚗 DVLD - Driver & Vehicle License Department Management System

DVLD is a desktop application built with a **layered (N-Tier) architecture** to manage the operations of a driver's license department. Written in C# with Windows Forms, it brings together all the core processes a DVLD office needs person records, driver/license applications, testing workflows, and user management into a single system.

<p align="center">
  <img src="screenshots/01-login.png" width="420">
  <img src="screenshots/02-manage-people.png" width="420">
</p>

<p align="center">
  <img src="screenshots/01-login.png" width="420">
  <img src="screenshots/02-manage-people.png" width="420">
</p>

## Features

### People Management
- Add, update, search people, and upload profile photos
- Link people to their Country/nationality

### Driver Management
- Create driver records from existing people
- List all licenses and application history for a driver

### Application Processes
- New Local Driving License
- Renew Driving License
- Replacement for Lost Driving License
- Replacement for Damaged Driving License
- Release Detained Driving License
- New International Driving License
- Retake Test

Each application is tracked with a status of **New / Cancelled / Completed**.

###  Test Management
- Test types: **Vision Test, Written Test, Street (Road) Test**
- Schedule test appointments
- Record test results (Take Test)
- A staged testing flow where a driver can't advance to the next test without passing the previous one

### License Management
- 7 different license classes (Small/Heavy Motorcycle, Ordinary, Commercial, Agricultural, Bus, Truck/Heavy Vehicle)
- View license history (First Time, Renewal, Damaged/Lost replacement)
- Detain and release license operations
- International license applications and viewing

### User Management & Security
- Add/update users, change password
- Secure authentication using **PBKDF2 (Rfc2898DeriveBytes) + SHA-256** password hashing with a salt and 50,000 iterations
- Login screen

## 🏗️Architecture

The project is built on a clean **3-tier architecture** with clearly separated responsibilities:

```
DVLD.sln
├── DVLD (WinForms)         → Presentation Layer (UI)
├── DVLD_Business           → Business Logic Layer (BLL)
├── DVLD_DataAccess         → Data Access Layer (DAL)
├── DVLD_Console            → Console app for testing/experimentation
└── DVLD_DataBase           → SQL Server database backup (.bak)
```

- **DVLD (UI):** Windows Forms-based user interface. Modules are organized into folders (`People`, `Drivers`, `Applications`, `Licenses`, `Tests`, `Users`, `LogIn`, `Global Classes`).
- **DVLD_Business:** Contains all business rules, validation logic, and entity classes (`clsPerson`, `clsDriver`, `clsApplication`, `clsLicense`, `clsTest`, `clsUser`, etc.).
- **DVLD_DataAccess:** Data access classes (`clsPersonData`, `clsDriverData`, `clsLicenseData`, etc.) that connect to SQL Server via ADO.NET.
- **DVLD_Console:** A simple console app used to test the Business/DataAccess layers without the UI.

##  Tech Stack

| Layer | Technology |
|---|---|
| Language | C# |
| UI | Windows Forms (.NET Framework 4.8) |
| Database | Microsoft SQL Server |
| Data Access | ADO.NET |
| Security | PBKDF2 (Rfc2898DeriveBytes) password hashing |

##  Getting Started

### Prerequisites
- Visual Studio 2019 or later
- .NET Framework 4.8
- Microsoft SQL Server (Express or higher)

### Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/<your-username>/DVLD.git
   ```

2. **Restore the database**
   - Open SQL Server Management Studio (SSMS).
   - Restore `DVLD_DataBase/DVLD.bak` into a database named `DVLD` using the `Restore Database` option.

3. **Check the connection settings**
   - Update the connection string in `DVLD_DataAccess/clsDataAccessSettings.cs` to match your own SQL Server setup:
     ```csharp
     public static string connectionString = "Server=.;Database=DVLD;User Id=sa;Password=123456";
     ```
   > **Note:** This repo contains a default placeholder connection string. Be sure to change the **server name, username, and password** to match your own environment.

4. **Run the project**
   - Open `DVLD.sln` in Visual Studio.
   - Make sure `DVLD - WinForms` is set as the startup project.
   - Press `F5` to build and run.

## Screenshots

<table>
  <tr>
    <td align="center"><img src="screenshots/01-login.png" width="400"><br><b>1. Log in as Admin</b></td>
    <td align="center"><img src="screenshots/02-manage-people.png" width="400"><br><b>2. Manage People</b></td>
  </tr>
  <tr>
    <td align="center"><img src="screenshots/03-add-person.png" width="400"><br><b>3. Add Person</b></td>
    <td align="center"><img src="screenshots/04-apply-license.png" width="400"><br><b>4. Apply for a Driving License</b></td>
  </tr>
  <tr>
    <td align="center"><img src="screenshots/05-local-applications.png" width="400"><br><b>5. Manage Local License Applications</b></td>
    <td align="center"><img src="screenshots/06-schedule-tests.png" width="400"><br><b>6. Schedule Driving Tests</b></td>
  </tr>
  <tr>
    <td align="center"><img src="screenshots/07-test-appointment.png" width="400"><br><b>7. Test Appointment</b></td>
    <td align="center"><img src="screenshots/08-take-test.png" width="400"><br><b>8. Take Scheduled Test</b></td>
  </tr>
  <tr>
    <td align="center"><img src="screenshots/09-issue-license.png" width="400"><br><b>9. Issue License for First Time</b></td>
    <td align="center"><img src="screenshots/10-international-license.png" width="400"><br><b>10. Issue International License</b></td>
  </tr>
  <tr>
    <td align="center"><img src="screenshots/11-detain-license.png" width="400"><br><b>11. Detain License</b></td>
    <td align="center"><img src="screenshots/12-replace-license.png" width="400"><br><b>12. Replace Damaged or Lost License</b></td>
  </tr>
  <tr>
    <td align="center"><img src="screenshots/13-license-history.png" width="400"><br><b>13. Person License History</b></td>
    <td align="center"><img src="screenshots/14-manage-users.png" width="400"><br><b>14. Manage Users</b></td>
  </tr>
  <tr>
    <td align="center"><img src="screenshots/15-edit-fees.png" width="400"><br><b>15. Edit Application & Test Fees</b></td>
    <td align="center"><img src="screenshots/16-architecture.png" width="400"><br><b>16. 3-Tier Architecture</b></td>
  </tr>
  <tr>
    <td align="center" colspan="2"><img src="screenshots/17-next-steps.png" width="400"><br><b>17. Next Steps</b></td>
  </tr>
</table>

## Notes

- This project was built for educational/portfolio purposes.
- It's designed to demonstrate layered architecture principles, data access with ADO.NET, and basic security practices such as password hashing.
