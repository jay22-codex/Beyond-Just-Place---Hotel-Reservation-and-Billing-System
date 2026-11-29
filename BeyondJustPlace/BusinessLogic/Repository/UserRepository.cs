using System;
using System.Data;
using System.Data.SqlClient;

namespace BusinessLogic.Repository
{
    public class UserRepository
    {
        private readonly string connectionString=DatabaseConfig.ConnectionString;
        public string Login(string username,string password)
        {
            using (SqlConnection c=new SqlConnection(connectionString))
            {
                c.Open();
                using (SqlTransaction tx=c.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        int id=0, failures=0;
                        string saved=null,role=null;
                        DateTime? until=null;
                        bool requiresChange=false;
                        using (SqlCommand cmd=new SqlCommand(@"
SELECT UserId, Password, Role, FailedLoginAttempts, LockoutUntil, MustChangePassword
FROM dbo.Users WITH (UPDLOCK,HOLDLOCK)
WHERE Username=@name AND IsActive=1",c,tx))
                        {
                            cmd.Parameters.Add("@name",SqlDbType.NVarChar,50).Value=(username??"").Trim();
                            using (SqlDataReader reader=cmd.ExecuteReader())
                            {
                                if(reader.Read())
                                {
                                    id=reader.GetInt32(0);
                                    saved=reader.GetString(1);
                                    role=reader.GetString(2);
                                    failures=reader.GetInt32(3);
                                    if(!reader.IsDBNull(4)) until=reader.GetDateTime(4);
                                    requiresChange=reader.GetBoolean(5);
                                }
                            }
                        }
                        if(id==0) { tx.Commit(); return ""; }
                        if(requiresChange || (until.HasValue && until.Value>DateTime.Now))
                        { tx.Commit(); return ""; }
                        if (!PasswordSecurity.Verify(password,saved))
                        {
                            using(SqlCommand fail=new SqlCommand(@"
UPDATE dbo.Users SET FailedLoginAttempts=@fail,
 LockoutUntil=CASE WHEN @fail>=5 THEN DATEADD(minute,15,SYSDATETIME()) ELSE NULL END
WHERE UserId=@id",c,tx))
                            {
                                fail.Parameters.Add("@fail",SqlDbType.Int).Value=failures+1;
                                fail.Parameters.Add("@id",SqlDbType.Int).Value=id;
                                fail.ExecuteNonQuery();
                            }
                            tx.Commit();return "";
                        }
                        using (SqlCommand success=new SqlCommand(@"
UPDATE dbo.Users SET Password=@hash, FailedLoginAttempts=0, LockoutUntil=NULL
WHERE UserId=@id",c,tx))
                        {
                            success.Parameters.Add("@hash",SqlDbType.NVarChar,300).Value=
                                PasswordSecurity.IsLegacy(saved)?PasswordSecurity.Hash(password):saved;
                            success.Parameters.Add("@id",SqlDbType.Int).Value=id;
                            success.ExecuteNonQuery();
                        }
                        tx.Commit();return role;
                    }
                    catch { try{tx.Rollback();}catch{} throw; }
                }
            }
        }
    }
}
