using System;
using System.Data;
using System.Data.SqlClient;

namespace BusinessLogic
{
    public static class AccountSecurityService
    {
        // Shared-server deployments must use their own bootstrap secrets, never demo defaults.
        private const string LocalAdminPassword = "admin123";
        private const string PreviousLocalAdminPassword = "Admin@BJP2026";
        private const string LocalFrontDeskPassword = "front123";
        private const string PreviousLocalFrontDeskPassword = "FrontDesk@BJP2026";

        internal static void EnsureStaffAccounts(SqlConnection connection)
        {
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    // Serialize first startup across processes before creating or checking the marker.
                    using (SqlCommand cmd = new SqlCommand(@"
DECLARE @result INT;
EXEC @result = sys.sp_getapplock @Resource=N'BJP.StaffProvisioning.v1',
    @LockMode=N'Exclusive', @LockOwner=N'Transaction', @LockTimeout=30000;
SELECT @result;", connection, transaction))
                    {
                        cmd.CommandTimeout = 60;
                        if (Convert.ToInt32(cmd.ExecuteScalar()) < 0)
                            throw new InvalidOperationException("Staff initialization is busy. Please restart the application.");
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.StaffProvisioning', N'U') IS NULL
    CREATE TABLE dbo.StaffProvisioning
    (
        Id INT NOT NULL CONSTRAINT PK_StaffProvisioning PRIMARY KEY,
        CompletedAt DATETIME2 NOT NULL CONSTRAINT DF_StaffProvisioning_CompletedAt DEFAULT SYSDATETIME()
    );", connection, transaction))
                        cmd.ExecuteNonQuery();

                    if (Scalar(connection, transaction, "SELECT COUNT(*) FROM dbo.StaffProvisioning WHERE Id=1") > 0)
                    {
                        MigratePreviousLocalDefaults(connection, transaction);
                        transaction.Commit();
                        return;
                    }

                    bool empty = Scalar(connection, transaction,
                        "SELECT COUNT(*) FROM dbo.Users WITH (UPDLOCK,HOLDLOCK)") == 0;
                    // Only active default accounts previously marked as requiring initial setup
                    // may be migrated. Configured accounts, renamed users and inactive records remain intact.
                    bool pending = Scalar(connection, transaction, @"
SELECT COUNT(*) FROM dbo.Users WHERE IsActive=1 AND MustChangePassword=1
AND ((Username=N'admin' AND Role=N'Admin') OR (Username=N'frontdesk' AND Role=N'FrontDesk'))") > 0;

                    if (empty || pending)
                    {
                        string adminPassword = Environment.GetEnvironmentVariable("BJP_INITIAL_ADMIN_PASSWORD");
                        string frontDeskPassword = Environment.GetEnvironmentVariable("BJP_INITIAL_FRONTDESK_PASSWORD");
                        bool useLocalDefaults = DatabaseConfig.UsesLocalDb && string.IsNullOrEmpty(adminPassword) && string.IsNullOrEmpty(frontDeskPassword);
                        if (useLocalDefaults)
                        {
                            adminPassword = LocalAdminPassword;
                            frontDeskPassword = LocalFrontDeskPassword;
                        }
                        if (!useLocalDefaults && (!IsStrong(adminPassword) || !IsStrong(frontDeskPassword) || adminPassword == frontDeskPassword))
                            throw new InvalidOperationException("Staff provisioning requires two different strong passwords. Set BJP_INITIAL_ADMIN_PASSWORD and BJP_INITIAL_FRONTDESK_PASSWORD before launching on a shared SQL Server or overriding local defaults.");
                        if (!DatabaseConfig.UsesLocalDb && (IsPublicDefault(adminPassword) || IsPublicDefault(frontDeskPassword)))
                            throw new InvalidOperationException("Local demonstration passwords cannot be used for shared-server provisioning.");

                        Provision(connection, transaction, "admin", "Admin", adminPassword, empty);
                        Provision(connection, transaction, "frontdesk", "FrontDesk", frontDeskPassword, empty);
                    }

                    using (SqlCommand cmd = new SqlCommand("INSERT INTO dbo.StaffProvisioning(Id) VALUES(1),(2)", connection, transaction))
                        cmd.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch
                {
                    try { transaction.Rollback(); } catch { }
                    throw;
                }
            }
        }

        // One-time upgrade of the previous public demonstration defaults only.
        // Never reset custom passwords, inactive accounts, or shared-server users.
        private static void MigratePreviousLocalDefaults(SqlConnection connection, SqlTransaction transaction)
        {
            if (!DatabaseConfig.UsesLocalDb ||
                !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("BJP_INITIAL_ADMIN_PASSWORD")) ||
                !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("BJP_INITIAL_FRONTDESK_PASSWORD"))) return;
            if (Scalar(connection, transaction, "SELECT COUNT(*) FROM dbo.StaffProvisioning WHERE Id=2") > 0) return;

            ReplacePreviousDefault(connection, transaction, "admin", "Admin", PreviousLocalAdminPassword, LocalAdminPassword);
            ReplacePreviousDefault(connection, transaction, "frontdesk", "FrontDesk", PreviousLocalFrontDeskPassword, LocalFrontDeskPassword);
            using (SqlCommand cmd = new SqlCommand("INSERT INTO dbo.StaffProvisioning(Id) VALUES(2)", connection, transaction))
                cmd.ExecuteNonQuery();
        }

        private static void ReplacePreviousDefault(SqlConnection connection, SqlTransaction transaction,
            string username, string role, string previousPassword, string newPassword)
        {
            object saved;
            using (SqlCommand cmd = new SqlCommand(@"
SELECT Password FROM dbo.Users WITH (UPDLOCK,HOLDLOCK)
WHERE Username=@name AND Role=@role AND IsActive=1 AND MustChangePassword=0;", connection, transaction))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@role", SqlDbType.NVarChar, 20).Value = role;
                saved = cmd.ExecuteScalar();
            }
            string stored = saved as string;
            if (!PasswordSecurity.Verify(previousPassword, stored)) return;
            using (SqlCommand cmd = new SqlCommand(@"
UPDATE dbo.Users SET Password=@hash, FailedLoginAttempts=0, LockoutUntil=NULL
WHERE Username=@name AND Role=@role AND IsActive=1 AND MustChangePassword=0;", connection, transaction))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@role", SqlDbType.NVarChar, 20).Value = role;
                cmd.Parameters.Add("@hash", SqlDbType.NVarChar, 300).Value = PasswordSecurity.Hash(newPassword);
                cmd.ExecuteNonQuery();
            }
        }

        private static bool IsPublicDefault(string password)
        {
            return password == LocalAdminPassword || password == LocalFrontDeskPassword ||
                password == PreviousLocalAdminPassword || password == PreviousLocalFrontDeskPassword;
        }

        private static int Scalar(SqlConnection connection, SqlTransaction transaction, string sql)
        {
            using (SqlCommand cmd = new SqlCommand(sql, connection, transaction))
                return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static void Provision(SqlConnection connection, SqlTransaction transaction,
            string username, string role, string password, bool empty)
        {
            string sql = empty ? @"
INSERT INTO dbo.Users(Username, Password, Role, IsActive, MustChangePassword, FailedLoginAttempts)
VALUES(@name, @hash, @role, 1, 0, 0);" : @"
UPDATE dbo.Users SET Password=@hash, MustChangePassword=0, FailedLoginAttempts=0, LockoutUntil=NULL
WHERE Username=@name AND Role=@role AND IsActive=1 AND MustChangePassword=1;";
            using (SqlCommand cmd = new SqlCommand(sql, connection, transaction))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@role", SqlDbType.NVarChar, 20).Value = role;
                cmd.Parameters.Add("@hash", SqlDbType.NVarChar, 300).Value = PasswordSecurity.Hash(password);
                cmd.ExecuteNonQuery();
            }
        }

        private static bool IsStrong(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length < 12 || text.Length > 100) return false;
            bool upper=false, lower=false, digit=false, symbol=false;
            foreach (char c in text)
            {
                if (char.IsUpper(c)) upper=true;
                else if (char.IsLower(c)) lower=true;
                else if (char.IsDigit(c)) digit=true;
                else symbol=true;
            }
            return upper && lower && digit && symbol;
        }
    }
}
