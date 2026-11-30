BEYOND JUST PLACE - ADMIN MDI BUILD FIX

Fixed AdminDashboard.cs (former line 129): Removed unsupported MdiClient.BorderStyle assignment, which caused CS1061.
Fixed FrontDesk-ReservationUI.cs: Removed unused variable restored and its assignment, clearing CS0219 without changing selection handling.

This is a source-only correction. Your existing SQL database and records are untouched.

INSTALL: Extract the complete source ZIP into a new folder, open BeyondJustPlace.sln, set UI as startup project, Clean Solution and Rebuild Solution.
To use changed-files ZIP instead, copy the included UI directory over the existing UI directory, preserving matching relative paths.

VERIFICATION: Source-level assertions and ZIP archive integrity checks completed in a non-Windows environment.
Windows Forms compilation and SQL-backed execution must be tested in Visual Studio on Windows.
