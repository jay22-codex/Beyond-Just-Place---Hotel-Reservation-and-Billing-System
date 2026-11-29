# Beyond Just Place – guest registration field and check-in notice fix

## Changed source files
- `UI/GuestAccountForm.Designer.cs`: The registration labels no longer cover the top borders of the textboxes. All five fields use a consistent Segoe UI font, fixed single-line height, and visible single-line border. Sign-in fields use the same border/height behavior.
- `UI/FrontDesk-CheckIn-CheckOut.cs`: Check-in now explains that a future booking cannot be checked in yet, showing both scheduled check-in date and today. It also shows a separate expired-stay notice. No payment verification is required on this screen.

## Install
1. Extract this ZIP into a new folder.
2. Open `BeyondJustPlace.sln` in Visual Studio.
3. Right-click `UI` > Set as Startup Project.
4. Build > Clean Solution, then Build > Rebuild Solution.
5. Open Browse Rooms > Log in / Sign up > Create guest account. Verify all five fields render as solid rectangles and can be typed in.
6. Open Staff Login > Front Desk > Check-in / Check-out. Select a confirmed booking dated in the future. The message should show the check-in date and today's date; the booking must remain unchanged.

## Behavior unchanged
- Guest registration, guest sign-in, staff authentication, reservations, payment flows, and SQL schema are untouched.
- No check-in is performed before the scheduled check-in date or after checkout; SQL enforces this too. Late check-in during an unexpired stay remains permitted, as before.

## Verification limits
ZIP and source consistency were checked in this environment. Full .NET Framework Windows Forms rendering and LocalDB transactions require testing in Visual Studio on Windows.
