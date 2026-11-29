# Beyond Just Place — Updated Klook-style Guest Booking (Windows Forms)

This is the **original C# WinForms project**, updated in place. It is not a website, not ASP.NET, and not a WebView application.

## Open in Visual Studio

1. Extract the ZIP and open `BeyondJustPlace.sln`.
2. Ensure Visual Studio has **.NET desktop development** and **.NET Framework 4.7.2 targeting pack** installed.
3. Make `UI` the startup project and start it with F5.
4. The redesigned **Browse Rooms & Reservations** window opens directly. Click **Staff login** in its top-right header to access the original staff login, Admin, or Front Desk dashboard.
5. LocalDB (`(localdb)\MSSQLLocalDB`) must be available for the existing database initializer, availability, accounts, and booking functions. Database and connection settings are unchanged in `UI/App.config`.

## Updated features

- Website-inspired desktop styling with coral buttons, neutral room cards, room photography, and a top-right guest **Log in / Sign up** button.
- Browsing before signing in; guest authentication required before proceeding to booking details and payment options.
- Date, adult/child, and room count search using the **original SQL-backed availability queries**.
- Functional filters for room type, available amenities, minimum bed count, and maximum nightly price, plus sorting and **Clear filters**.
- Rates are filtered per available room, so the room selected obeys the maximum-price filter.
- Room cards show actual configured description, bed count, capacity, size, starting nightly rate, availability, and up to four amenities. **Room details & amenities** displays the full amenities list.
- Selected rooms, guest capacity, date-range total, checkout gate, and reservation submission retain the existing business services.
- Responsive compact cards and a two-row search/filter layout at narrower desktop widths.

## Security and booking notes

- The **Browse Rooms** form is now the startup window. Hotel **staff login** is a separate top-right button, alongside guest **Log in / Sign up**. Staff logout returns to the room catalogue.
- The original secure guest **registration/password and sign-in** behavior remains in place. Removing credentials without a verified alternative (e.g., authenticated email OTP from a trusted server) would allow account impersonation. No unsafe passwordless bypass has been introduced.
- The original first-time staff account setup mechanism is untouched; opening Browse Rooms does not require or invoke staff password setup.
- GCash deposits remain pending staff verification. The project does not directly process card payments or automatically mark GCash paid.
- Room photos are existing bundled assets for the standard room types; new custom types require new matching photo assets.

## Verification

- The updated source references existing `BusinessLogic`, `Model`, room images, SQL initialization, and booking code.
- File contents and ZIP integrity are checked. **Compilation and live SQL/WinForms execution must be tested on Windows in Visual Studio**, because this environment does not have Windows/.NET Framework build tools or a LocalDB server.

For startup, staff login, and logout navigation changes, see `README_STARTUP_STAFF_LOGIN_FIX.md`.
