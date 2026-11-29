using System;
using System.Data;
using System.Data.SqlClient;

namespace BusinessLogic
{
    public class AccountSecurityService
    {
        public bool NeedsInitialSetup()
        {
            using (SqlConnection connection = new SqlConnection(DatabaseConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(*) FROM dbo.Users
WHERE Username IN(N'admin',N'frontdesk') AND MustChangePassword=1 AND IsActive=1", connection))
            {
                connection.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void ConfigureInitialPasswords(string admin, string adminConfirm,
            string frontdesk, string frontdeskConfirm)
        {
            if (admin != adminConfirm || frontdesk != frontdeskConfirm)
                throw new InvalidOperationException("Passwords and confirmations must match.");
            if (admin == frontdesk)
                throw new InvalidOperationException("Use different passwords for Admin and Front Desk.");
            if (!IsStrong(admin) || !IsStrong(frontdesk))
                throw new InvalidOperationException(
                    "Passwords need at least 12 characters with uppercase, lowercase, digit and symbol.");
            if (admin == "admin123" || frontdesk == "frontdesk123")
                throw new InvalidOperationException("Do not reuse the original demonstration passwords.");

            using (SqlConnection connection = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        ChangeInitial(connection,transaction,"admin",admin);
                        ChangeInitial(connection,transaction,"frontdesk",frontdesk);
                        AuditTrail.Record(connection,transaction,"Installer","Secure initial accounts","Users",0,
                            "Default staff passwords replaced; password values intentionally omitted.");
                        transaction.Commit();
                    }
                    catch { try { transaction.Rollback(); } catch { } throw; }
                }
            }
        }
        private static void ChangeInitial(SqlConnection c, SqlTransaction tx,
            string username, string password)
        {
            using (SqlCommand cmd = new SqlCommand(@"
UPDATE dbo.Users SET Password=@hash,MustChangePassword=0,
    FailedLoginAttempts=0,LockoutUntil=NULL
WHERE Username=@username AND IsActive=1", c, tx))
            {
                cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@hash", SqlDbType.NVarChar, 300).Value = PasswordSecurity.Hash(password);
                if (cmd.ExecuteNonQuery()!=1)
                    throw new InvalidOperationException("Active default account '"+username+"' not found.");
            }
        }
        private static bool IsStrong(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length < 12 || text.Length > 128) return false;
            bool upper=false,lower=false,digit=false,symbol=false;
            foreach(char c in text)
            {
                if(char.IsUpper(c))upper=true;
                else if(char.IsLower(c))lower=true;
                else if(char.IsDigit(c))digit=true;
                else symbol=true;
            }
            return upper && lower && digit && symbol;
        }
    }
}
