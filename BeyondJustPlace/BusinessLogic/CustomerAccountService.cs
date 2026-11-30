using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;

namespace BusinessLogic
{
    public sealed class CustomerAccountProfile
    {
        public int CustomerAccountId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string ContactNumber { get; set; }
    }

    // Customer booking accounts are NOT staff accounts and have no Admin/FrontDesk permissions.
    public sealed class CustomerAccountService
    {
        private readonly string connectionString = DatabaseConfig.ConnectionString;

        public CustomerAccountProfile Register(string fullName, string contact, string email,
            string password, string confirmation)
        {
            fullName = (fullName ?? "").Trim();
            contact = (contact ?? "").Trim();
            email = NormalizeEmail(email);
            if (fullName.Length < 2 || fullName.Length > 255 || contact.Length < 5 || contact.Length > 50)
                throw new InvalidOperationException("Enter your full name and valid contact number.");
            if (password != confirmation)
                throw new InvalidOperationException("Passwords do not match.");
            if (password == null || password.Length < 10 || password.Length > 128 ||
                !HasLetterAndDigit(password))
                throw new InvalidOperationException("Password must have 10-128 characters and include letters and numbers.");
            string hash = PasswordSecurity.Hash(password);
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(@"
INSERT INTO dbo.CustomerAccounts(Email,PasswordHash,FullName,ContactNumber)
OUTPUT INSERTED.CustomerAccountId
VALUES(@email,@hash,@name,@contact)", connection))
            {
                command.Parameters.Add("@email", SqlDbType.NVarChar,254).Value = email;
                command.Parameters.Add("@hash", SqlDbType.NVarChar,300).Value = hash;
                command.Parameters.Add("@name", SqlDbType.NVarChar,255).Value = fullName;
                command.Parameters.Add("@contact", SqlDbType.NVarChar,50).Value = contact;
                connection.Open();
                try
                {
                    return new CustomerAccountProfile {
                        CustomerAccountId = Convert.ToInt32(command.ExecuteScalar()),
                        Email = email, FullName = fullName, ContactNumber = contact
                    };
                }
                catch(SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                {
                    throw new InvalidOperationException("This email is already registered. Please sign in instead.", ex);
                }
            }
        }

        public CustomerAccountProfile SignIn(string email, string password)
        {
            email = NormalizeEmail(email);
            if (string.IsNullOrEmpty(password))
                throw new InvalidOperationException("Enter your email and password.");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction tx = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        int id=0, attempts=0;
                        bool active=false;
                        DateTime? lockedUntil=null;
                        string saved=null, name=null, contact=null;
                        using (SqlCommand get = new SqlCommand(@"
SELECT CustomerAccountId,PasswordHash,FullName,ContactNumber,IsActive,FailedAttempts,LockedUntil
FROM dbo.CustomerAccounts WITH (UPDLOCK,HOLDLOCK) WHERE Email=@email",connection,tx))
                        {
                            get.Parameters.Add("@email",SqlDbType.NVarChar,254).Value=email;
                            using(SqlDataReader reader=get.ExecuteReader())
                            {
                                if(reader.Read())
                                {
                                    id=reader.GetInt32(0); saved=reader.GetString(1);
                                    name=reader.GetString(2); contact=reader.GetString(3);
                                    active=reader.GetBoolean(4); attempts=reader.GetInt32(5);
                                    if(!reader.IsDBNull(6))lockedUntil=reader.GetDateTime(6);
                                }
                            }
                        }
                        if (id == 0 || !active || (lockedUntil.HasValue && lockedUntil.Value > DateTime.Now))
                        {
                            tx.Commit();
                            throw new InvalidOperationException("Invalid credentials, inactive account, or temporarily locked account.");
                        }
                        bool valid=PasswordSecurity.Verify(password,saved);
                        using (SqlCommand update = new SqlCommand(@"
UPDATE dbo.CustomerAccounts SET FailedAttempts=@fail,LockedUntil=@until,
PasswordHash=@hash WHERE CustomerAccountId=@id",connection,tx))
                        {
                            update.Parameters.Add("@id",SqlDbType.Int).Value=id;
                            update.Parameters.Add("@fail",SqlDbType.Int).Value=valid?0:attempts+1;
                            update.Parameters.Add("@until",SqlDbType.DateTime2).Value=
                                !valid && attempts+1 >= 5 ? (object)DateTime.Now.AddMinutes(15) : DBNull.Value;
                            update.Parameters.Add("@hash",SqlDbType.NVarChar,300).Value=
                                valid && PasswordSecurity.IsLegacy(saved) ? PasswordSecurity.Hash(password) : saved;
                            update.ExecuteNonQuery();
                        }
                        tx.Commit();
                        if(!valid)
                            throw new InvalidOperationException("Invalid email or password. Repeated attempts temporarily lock the account.");
                        return new CustomerAccountProfile {
                            CustomerAccountId=id, Email=email, FullName=name, ContactNumber=contact
                        };
                    }
                    catch
                    {
                        try { if(tx.Connection != null) tx.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        public CustomerAccountProfile GetActiveAccount(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(@"
SELECT CustomerAccountId,Email,FullName,ContactNumber
FROM dbo.CustomerAccounts WHERE CustomerAccountId=@id AND IsActive=1",connection))
            {
                command.Parameters.Add("@id",SqlDbType.Int).Value=id;
                connection.Open();
                using(SqlDataReader reader=command.ExecuteReader())
                {
                    if(!reader.Read())return null;
                    return new CustomerAccountProfile {
                        CustomerAccountId=reader.GetInt32(0),Email=reader.GetString(1),
                        FullName=reader.GetString(2),ContactNumber=reader.GetString(3)
                    };
                }
            }
        }
        private static string NormalizeEmail(string email)
        {
            email=(email??"").Trim().ToLowerInvariant();
            if(email.Length>254 || email.Length<5)
                throw new InvalidOperationException("Enter a valid email address.");
            try
            {
                MailAddress check=new MailAddress(email);
                if(!string.Equals(check.Address,email,StringComparison.OrdinalIgnoreCase))throw new FormatException();
            }
            catch{throw new InvalidOperationException("Enter a valid email address.");}
            return email;
        }
        private static bool HasLetterAndDigit(string input)
        {
            bool letter=false,digit=false;
            foreach(char c in input){if(char.IsLetter(c))letter=true;if(char.IsDigit(c))digit=true;}
            return letter && digit;
        }
    }
}
