# Beyond Just Place — Startup and Staff Login Navigation Fix

This is the existing **C# Windows Forms / .NET Framework 4.7.2** hotel booking system, not a website. All existing SQL Server / LocalDB configuration, room inventory, guest accounts, staff accounts, and reservation services remain in place.

## What was corrected

- `UI/Program.cs`: the startup form is now `GuestRoomAvailabilityForm` instead of `Login`. `DatabaseInitializer.Initialize()` still runs first.
- `UI/GuestRoomAvailabilityForm.cs`: **Staff login** opens the existing `Login` window and temporarily hides (does not close) the guest room page. If staff cancels login or closes the login screen, the guest room page returns. Staff logout from either Admin or Front Desk also brings guests back to the original room page, with refreshed availability.
- `UI/Login.cs`: supports being opened from the guest room page, without breaking its parameterless constructor or opening a second guest booking screen. Staff logout from this flow closes the login window and restores browsing.
- `UI/GuestRoomAvailabilityForm.cs`: submitting a successful reservation refreshes the room list **without closing the startup form**. The existing modal room-browsing flow continues to close if opened as a dialog from another screen.
- Preserves the prior fix for missing `dbo.RoomTypes.Amenities`, which adds the column before using it in another SQL command.

## Open and run on Windows

1. Extract **all files** from the full-project ZIP to a new folder (do not launch the ZIP itself).
2. Open `BeyondJustPlace.sln` in Visual Studio on Windows.
3. Ensure the **.NET desktop development** workload and **.NET Framework 4.7.2 targeting pack** are installed.
4. Right-click the `UI` project and choose **Set as Startup Project**.
5. Confirm the SQL Server/LocalDB instance in `UI/App.config` is installed/accessible. Use the existing database—do not delete it.
6. Build the solution, then press **F5**.

## Functional test checklist for Windows

- [ ] On launch: **Browse rooms & reservations** opens directly, not the staff login.
- [ ] The room search, photos, filters, date selection, capacity, and amenities still load from your existing database.
- [ ] Click **Staff login**: the staff login screen opens and the program stays running.
- [ ] Click **Back to Browse Rooms**: the guest booking page returns.
- [ ] Enter a valid **Admin** account: the Admin dashboard opens. Logout: the guest booking page returns.
- [ ] Enter a valid **FrontDesk** account: the Front Desk dashboard opens. Logout: the guest booking page returns.
- [ ] Register/sign in as a **guest** from the top-right button; choose rooms and complete a test reservation. Confirm the reference is saved to SQL and guest browsing remains open.
- [ ] Restart the application and confirm your rooms/accounts/reservations remain in the database.

## Verification limits

The changed files were inspected and the source-level navigation checks and ZIP integrity checks were run. **A full Windows .NET Framework compilation, actual GUI clicks, and a live LocalDB reservation were not possible in this Linux environment**, so this is not a claim of end-to-end runtime certification. The checklist above needs to be completed on your machine.
