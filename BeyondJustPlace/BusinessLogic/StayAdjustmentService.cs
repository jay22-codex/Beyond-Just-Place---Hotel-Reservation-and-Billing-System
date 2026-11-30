using System;
using System.Data;
using System.Data.SqlClient;

namespace BusinessLogic
{
    public sealed class StayAdjustmentService
    {
        public void ExtendCheckoutDate(int reservationId, DateTime newDate, string reason, string actor)
        {
            reason=(reason??"").Trim();
            if(reservationId<=0 || reason.Length<10 || reason.Length>500)
                throw new InvalidOperationException("Provide a valid checked-in reservation and a reason (10 to 500 characters).");
            if(string.IsNullOrWhiteSpace(actor))
                throw new InvalidOperationException("The staff account must be identified.");
            if(newDate.Date<DateTime.Today)
                throw new InvalidOperationException("New checkout date cannot be in the past.");
            using(SqlConnection c=new SqlConnection(DatabaseConfig.ConnectionString))
            {
                c.Open();
                using(SqlTransaction tx=c.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        DateTime oldDate;
                        using(SqlCommand cmd=new SqlCommand(@"
SELECT CheckOutDate, CheckOutTime FROM dbo.Reservations WITH (UPDLOCK,HOLDLOCK)
WHERE ReservationId=@id AND ReservationStatus=N'Checked In'",c,tx))
                        {
                            cmd.Parameters.Add("@id",SqlDbType.Int).Value=reservationId;
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException("Select a checked-in reservation to extend.");
                                oldDate = Convert.ToDateTime(reader["CheckOutDate"]).Date
                                    .Add((TimeSpan)reader["CheckOutTime"]);
                            }
                        }
                        if(newDate.Date<=oldDate.Date)
                            throw new InvalidOperationException("A stay extension must be after the original checkout date.");
                        // Check EVERY room belonging to this booking, not just the primary room.
                        using(SqlCommand conflict=new SqlCommand(@"
SELECT COUNT(*) FROM dbo.Reservations otherBooking WITH (UPDLOCK,HOLDLOCK)
WHERE otherBooking.ReservationId<>@id
 AND otherBooking.ReservationStatus IN(N'Pending',N'Confirmed',N'Checked In')
 AND (otherBooking.CheckInDate<CONVERT(date,@newAt)
      OR (otherBooking.CheckInDate=CONVERT(date,@newAt) AND otherBooking.CheckInTime<CONVERT(time,@newAt)))
 AND (otherBooking.CheckOutDate>CONVERT(date,@oldAt)
      OR (otherBooking.CheckOutDate=CONVERT(date,@oldAt) AND otherBooking.CheckOutTime>CONVERT(time,@oldAt)))
 AND EXISTS(
    SELECT 1 FROM dbo.Rooms rm
    WHERE (EXISTS(SELECT 1 FROM dbo.ReservationRooms mine WHERE mine.ReservationId=@id AND mine.RoomId=rm.RoomId)
           OR (NOT EXISTS(SELECT 1 FROM dbo.ReservationRooms mine WHERE mine.ReservationId=@id)
               AND rm.RoomId=(SELECT RoomId FROM dbo.Reservations WHERE ReservationId=@id)))
      AND (EXISTS(SELECT 1 FROM dbo.ReservationRooms theirs
                   WHERE theirs.ReservationId=otherBooking.ReservationId AND theirs.RoomId=rm.RoomId)
           OR (NOT EXISTS(SELECT 1 FROM dbo.ReservationRooms theirs WHERE theirs.ReservationId=otherBooking.ReservationId)
               AND otherBooking.RoomId=rm.RoomId)))",c,tx))
                        {
                            conflict.Parameters.Add("@id",SqlDbType.Int).Value=reservationId;
                            conflict.Parameters.Add("@oldAt",SqlDbType.DateTime2).Value=oldDate;
                            conflict.Parameters.Add("@newAt",SqlDbType.DateTime2).Value=newDate.Date.Add(oldDate.TimeOfDay);
                            if(Convert.ToInt32(conflict.ExecuteScalar())>0)
                                throw new InvalidOperationException("A selected room is reserved for another guest during the requested extension.");
                        }
                        using(SqlCommand update=new SqlCommand(@"
UPDATE dbo.Reservations SET CheckOutDate=@newDate,
 CheckOutAdjustedAt=SYSDATETIME(), CheckOutAdjustedBy=@actor,
 CheckOutAdjustmentReason=@reason
WHERE ReservationId=@id AND ReservationStatus=N'Checked In'",c,tx))
                        {
                            update.Parameters.Add("@id",SqlDbType.Int).Value=reservationId;
                            update.Parameters.Add("@newDate",SqlDbType.Date).Value=newDate.Date;
                            update.Parameters.Add("@actor",SqlDbType.NVarChar,100).Value=actor.Trim();
                            update.Parameters.Add("@reason",SqlDbType.NVarChar,500).Value=reason;
                            if(update.ExecuteNonQuery()!=1)
                                throw new InvalidOperationException("Reservation changed while extending the stay.");
                        }
                        AuditTrail.Record(c,tx,actor,"Extend checkout date","Reservations",reservationId,
                            oldDate.ToString("yyyy-MM-dd")+" to "+newDate.ToString("yyyy-MM-dd")+". Reason: "+reason);
                        tx.Commit();
                    }
                    catch { try{tx.Rollback();}catch{}throw; }
                }
            }
        }
    }
}
