# Booking ID search fix

Check-Out and Billing now accept a name, 10003, #10003, or BJP-R010003. IDs match ReservationId exactly and only Checked In records are returned. A duplicate-name search lists up to 10 matching booking IDs instead of choosing one. Search again using an exact ID. Changing the checkout search clears the previous bill; Billing clears the previous bill on a new search, including failed searches. The checkout guest label shows the selected booking ID. No database schema changes are necessary.

Test in Visual Studio: rebuild UI; create multiple checked-in reservations with the same guest name, search that name and confirm the matching IDs appear; search each ID in all three formats; confirm its guest, rooms and bill; try a missing or non-checked-in ID; try an invalid prefixed ID; verify billing opens with the correct booking ID; ensure a failed search does not leave a previous bill payable. Do not reset your database.

Source logic checked in this environment; native Windows/LocalDB execution was not available.
