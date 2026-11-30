# Beyond Just Place — Editable Check-in and Check-out Times

This is an update to the existing **C# Windows Forms (.NET Framework 4.7.2)** project, not a website.

## What's changed

- **Browse Rooms / Make a Reservation:** Choose separate check-in and check-out dates and **editable times** (12-hour AM/PM pickers), including stays that begin and end on the same date.
- **Front Desk — New Walk-In:** Choose both dates and times. Walk-in arrivals must be for today and cannot be checked in before their selected arrival time. For a future arrival, make a normal reservation instead.
- **Reservation review, Front Desk Check-In, and Admin lists:** Show the saved times rather than fixed 2:00 PM / noon text.
- **Database:** Adds `Reservations.CheckInTime` and `Reservations.CheckOutTime` as `TIME(0)` fields. The initializer performs the upgrade automatically, retaining existing data.
- **Availability:** Uses full date/time ranges, even when checking multiple rooms. A reservation ending at 10:00 AM does not overlap another that starts at 10:00 AM in the same room. Attempts to reserve genuinely overlapping times remain blocked by SQL validation before booking submission.
- **Billing:** A same-calendar-day stay is charged **at least one nightly rate**, under the existing rate policy. Saved times appear on receipts. Existing full-day stays retain the existing date-based number-of-nights calculation.
- **Check-in:** Staff ID verification and confirmed status are still required. Check-in cannot occur before the selected arrival date and time, or after checkout time.

## Existing records / migrations

Existing reservations are **not deleted** and are upgraded with historic defaults:

| Column | Value for old bookings |
|---|---|
| CheckInTime | 14:00 (2:00 PM) |
| CheckOutTime | 12:00 (12:00 PM) |

The old `CK_Reservations_Dates` date-only restriction is replaced by a constraint that checks the entire date + time range. This permits same-day stays only when checkout time is later than check-in time. Schema changes are performed in separate SQL commands to avoid the SQL Server `Invalid column name` batch-compilation problem.

The application's database name is `BeyondJustPlaceDB`; its configured SQL Server instance is generally `(localdb)\MSSQLLocalDB` unless changed in App.config. The database is never dropped or reset by this update. Back up your existing database before upgrading.

## Install

1. Close Visual Studio and the running hotel application.
2. Extract the **complete updated project** ZIP into a new folder. (Keep your existing folder as a backup.)
3. Open `BeyondJustPlace.sln`, set project **UI** as Startup Project.
4. Choose **Build > Clean Solution**, then **Build > Rebuild Solution**.
5. Press F5. DatabaseInitializer should add the missing columns automatically on startup.
6. Test the cases below against your local SQL Server.

If the database auto-migration fails, the same operations are available in `OPTIONAL_RESERVATION_TIME_MIGRATION.sql`, intended for the correct server/database. Do not run it against a different database.

## Suggested Windows/LocalDB QA checklist

- [ ] Register/sign in to a guest account, choose same-day check-in 2 PM / check-out 8 PM, choose available room, and submit. Confirm SQL saves both times.
- [ ] Reserve another non-overlapping slot (after 8 PM) in the same room; confirm availability works. An overlapping 7 PM attempt should be blocked.
- [ ] View both times in Front Desk Reservation review; confirm the reservation without recording a payment.
- [ ] Attempt staff check-in earlier than the scheduled check-in time; confirm it is blocked with a date/time warning.
- [ ] At/after the scheduled arrival time, verify physical ID and check in; confirm room keys and status are updated.
- [ ] Perform a same-day walk-in with arrival today and departure later today; ensure billing charges at least one night.
- [ ] Check the Admin dashboard, reservation records, and billing receipt for saved timestamps.
- [ ] Check that existing (older) reservations still appear with 2 PM / 12 PM defaults and that payments and account records are unchanged.

## Verification limits

The source layout, project references, XML, SQL parameter names, matching fields, booking-range comparisons, and ZIP integrity have been checked. This environment does not include Windows, Visual Studio/.NET Framework build tools, or the local SQL Server instance, so a native build and live SQL/WinForms runtime test are still required on your PC.
