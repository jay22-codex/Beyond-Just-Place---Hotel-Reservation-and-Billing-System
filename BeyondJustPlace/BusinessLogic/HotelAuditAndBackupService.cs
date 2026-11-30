using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace BusinessLogic
{
    public sealed class HotelAuditAndBackupService
    {
        public DataTable GetRecentAuditEvents()
        {
            DataTable table=new DataTable();
            using(SqlConnection c=new SqlConnection(DatabaseConfig.ConnectionString))
            using(SqlCommand cmd=new SqlCommand(@"
SELECT TOP(1000) EventTime,Actor,Action,RecordType,RecordId,Details
FROM dbo.AuditLog ORDER BY AuditId DESC",c))
            using(SqlDataAdapter adapter=new SqlDataAdapter(cmd))adapter.Fill(table);
            return table;
        }

        public void BackupDatabase(string filename, string actor)
        {
            if(!DatabaseConfig.UsesLocalDb)
                throw new InvalidOperationException(
                    "Back up the shared SQL server from its database administrator's backup schedule.");
            if(string.IsNullOrWhiteSpace(filename) ||
                !string.Equals(Path.GetExtension(filename),".bak",StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Select a .bak file location.");
            using(SqlConnection c=new SqlConnection(DatabaseConfig.MasterConnectionString))
            {
                c.Open();
                using(SqlCommand cmd=new SqlCommand(@"
BACKUP DATABASE [BeyondJustPlaceDB] TO DISK=@path WITH INIT,CHECKSUM",c))
                {
                    cmd.CommandTimeout=180;
                    cmd.Parameters.Add("@path",SqlDbType.NVarChar,4000).Value=Path.GetFullPath(filename);
                    cmd.ExecuteNonQuery();
                }
            }
            using(SqlConnection c=new SqlConnection(DatabaseConfig.ConnectionString))
            {
                c.Open();
                using(SqlCommand cmd=new SqlCommand(@"
INSERT INTO dbo.AuditLog(Actor,Action,RecordType,RecordId,Details)
VALUES(@actor,N'LocalDB backup created',N'Database',NULL,N'Backup file created on local PC')",c))
                {
                    cmd.Parameters.Add("@actor",SqlDbType.NVarChar,100).Value=actor??"Admin";
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
