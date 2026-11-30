using System;
using System.Data;
using System.Data.SqlClient;

namespace BusinessLogic
{
    public static class AuditTrail
    {
        public static void Record(SqlConnection connection, SqlTransaction transaction,
            string actor, string action, string recordType, int recordId, string details)
        {
            using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO dbo.AuditLog(Actor,Action,RecordType,RecordId,Details)
VALUES(@actor,@action,@type,@id,@details)", connection, transaction))
            {
                cmd.Parameters.Add("@actor", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(actor) ? "System" : actor.Trim();
                cmd.Parameters.Add("@action", SqlDbType.NVarChar, 100).Value = action;
                cmd.Parameters.Add("@type", SqlDbType.NVarChar, 50).Value = recordType;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = recordId;
                cmd.Parameters.Add("@details", SqlDbType.NVarChar, 1000).Value =
                    string.IsNullOrWhiteSpace(details) ? (object)DBNull.Value : details.Trim();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
