# Beyond Just Place – Deactivated Records `CreatedAt` repair + Admin MDI

## Fixes included

1. **SQL migration:** `DatabaseInitializer.EnsureSchema()` now adds `CreatedAt` to older `Users`, `Guests`, and `Rooms` tables when missing. The SQL statement for each table is executed separately so SQL Server compiles queries after the schema update. Existing records are retained. A legacy row with no historical creation date remains `NULL` rather than being falsely dated today; new records get `SYSDATETIME()` by default.
2. **Deactivated guest detail:** When a legacy guest has a NULL creation timestamp, the detail panel displays `Not recorded (older record)`.
3. **Admin MDI:** `AdminDashboard` is a WinForms MDI parent. The persistent left navigation opens Room Type Setup, Guest Maintenance, Availability View, Deactivated Accounts, Audit History, Room Management, User Management, Reservation Records, and Billing Records as embedded maximized MDI child pages in the dashboard's right content area. Clicking Dashboard restores the original dashboard. Child-page Close returns to Dashboard. Only one admin page remains open at a time.
4. **Not changed:** Guest browsing still opens at startup. Login/logout routing, staff permissions, SQL connection configuration, booking flow, Front Desk screens, real payments, and saved data are retained.

**Small Add/Edit Room/User dialogs, confirmation prompts and the backup file picker remain modal intentionally**; these are actions within the MDI pages rather than standalone Admin navigation screens.

## Steps

1. Make a backup of the current project folder and, if possible, the SQL database before replacing your files.
2. Extract the complete ZIP to a **new folder** (avoid mixing it with older `bin/obj`).
3. Open `BeyondJustPlace.sln` in Visual Studio on Windows.
4. Right-click the `UI` project → Set as Startup Project. Build → Clean Solution; Build → Rebuild Solution.
5. Run the program. Open `Staff Login`, sign in with an Admin account.
6. Open `Deactivated Accounts`: test each of the three tabs. Navigate through Room Type Setup, Guest Maintenance, Availability, Audit, Manage Rooms, Manage Users, Reservations, and Billing; click Dashboard to return.
7. Confirm records are retained after navigating, and that the app still starts on Browse Rooms.

No database reset is needed. DatabaseInitializer automatically performs the upgrade. If an old executable is being run or your database connection points to a different instance, the optional `Fix_CreatedAt_Existing_Database.sql` can be used in SSMS after selecting the correct database.

## Verification scope

Source code and project-file structure were inspected and patched; all project files and ZIP CRC were checked. This environment does not have Visual Studio/.NET Framework 4.7.2 WinForms or your local SQL Server instance, so it cannot compile, launch, visually test the MDI forms, or verify database results on your PC. Run the steps above for final integration testing.
