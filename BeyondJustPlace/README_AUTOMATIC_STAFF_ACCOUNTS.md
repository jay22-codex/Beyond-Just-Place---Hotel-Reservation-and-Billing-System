# Automatic staff accounts (local classroom/demo installations)

Open BeyondJustPlace.sln, set UI as startup project, rebuild, run normally. The startup initializer automatically creates the staff accounts once for a new LocalDB database or migrates active default accounts still flagged for initial setup. No Windows administrator elevation or password setup form is needed for normal LocalDB use.

| Username | Default password | Role |
|---|---|---|
| admin | admin123 | Admin |
| frontdesk | front123 | FrontDesk |

These are public demonstration defaults, not production secrets. Do not use them for a live hotel. Custom configured passwords are preserved. For LocalDB installations provisioned by the prior automatic-account release, a one-time migration replaces the old public defaults Admin@BJP2026 and FrontDesk@BJP2026 only when the corresponding active account still matches that old password. Inactive and deleted accounts are not restored. An Admin who intentionally selected an identical old public default will also receive the replacement. The upgrade is skipped when deployment password overrides are set. Admin can change passwords, add accounts, and activate/deactivate accounts from Manage Users. Deactivation is retained instead of permanent deletion. The StaffProvisioning table records completion so accounts are not recreated even if rows are removed. Do not delete the database or provisioning marker.

For a fresh shared SQL Server deployment, supply two different strong passwords through environment variables BJP_INITIAL_ADMIN_PASSWORD and BJP_INITIAL_FRONTDESK_PASSWORD in the deployment environment before launching (no in-app setup). The same variables can override demo defaults on a new LocalDB. Already configured databases need no new secrets. A shared server never automatically receives the public demo passwords. Passwords are hashed using existing PasswordSecurity. Login lockout and inactive-account checks are unchanged.

If copying the changed files into an existing solution, replace all provided files at their matching relative paths. The two obsolete UI/InitialSecuritySetupForm*.cs files can be deleted; UI.csproj no longer includes them.

Test checklist: fresh LocalDB creates both accounts; open Staff Login and sign in as each; change Admin password and restart; add a user and deactivate FrontDesk and restart; confirm that new/changed passwords persist and inactive account cannot log in; confirm older configured databases retain their custom passwords; confirm previous public defaults migrate once and never reset later changes. Independent LocalDBs do not synchronize staff edits across PCs; use one shared SQL Server for centralized staff administration.

Source and ZIP checks performed; no native Windows/SQL Server test in the build environment.
